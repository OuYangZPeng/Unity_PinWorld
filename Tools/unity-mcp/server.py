#!/usr/bin/env python3
"""Minimal stdio MCP server that drives the Unity Editor through PinWorldMcpBridge.

Zero third-party dependencies: the MCP stdio transport is newline-delimited
JSON-RPC 2.0, so we implement the small subset we need by hand.

Bridge location: Assets/Editor/PinWorldMcpBridge.cs (listens on 127.0.0.1:6400).
"""

import json
import os
import socket
import subprocess
import sys
import time
from urllib.parse import quote

HOST = os.environ.get("PINWORLD_MCP_HOST", "127.0.0.1")
PORT = int(os.environ.get("PINWORLD_MCP_PORT", "6400"))

SERVER_NAME = "unity-pinworld"
SERVER_VERSION = "0.1.0"
DEFAULT_PROTOCOL = "2024-11-05"


def _project_root():
    override = os.environ.get("PINWORLD_UNITY_PROJECT")
    if override:
        return os.path.abspath(override)
    here = os.path.dirname(os.path.abspath(__file__))
    candidate = os.path.abspath(os.path.join(here, "..", ".."))
    if os.path.isdir(os.path.join(candidate, "ProjectSettings")):
        return candidate
    return here


PROJECT_ROOT = _project_root()


def log(message):
    sys.stderr.write("[unity-mcp] %s\n" % message)
    sys.stderr.flush()


class UnityError(RuntimeError):
    pass


def _encode(params):
    parts = []
    for key, value in params.items():
        if value is None:
            continue
        if isinstance(value, (list, tuple)):
            for item in value:
                parts.append((key, item))
        else:
            parts.append((key, value))
    return "&".join(
        "%s=%s" % (quote(str(k), safe=""), quote(str(v), safe="")) for k, v in parts
    )


def rpc(command, timeout=40.0, **params):
    payload = "cmd=" + quote(command, safe="")
    encoded = _encode(params)
    if encoded:
        payload += "&" + encoded

    try:
        sock = socket.create_connection((HOST, PORT), timeout=5.0)
    except OSError as exc:
        raise UnityError(
            "无法连接 Unity 桥接 127.0.0.1:%d (%s)。请确认 Unity 编辑器已打开本工程，"
            "且 Assets/Editor/PinWorldMcpBridge.cs 已编译（菜单 Tools/PinWorld MCP/Status 可查看状态）。"
            % (PORT, exc)
        )

    try:
        sock.settimeout(timeout)
        sock.sendall((payload + "\n").encode("utf-8"))
        buffer = b""
        while True:
            chunk = sock.recv(65536)
            if not chunk:
                break
            buffer += chunk
            if buffer.endswith(b"\n"):
                break
    except socket.timeout:
        raise UnityError("Unity 未在 %.0f 秒内响应（可能正在编译或导入资源）" % timeout)
    finally:
        try:
            sock.close()
        except OSError:
            pass

    text = buffer.decode("utf-8", "replace").strip()
    if not text:
        raise UnityError("Unity 桥接返回了空响应（编辑器可能刚刚发生域重载，请重试）")

    try:
        reply = json.loads(text)
    except ValueError:
        raise UnityError("Unity 响应不是合法 JSON: %s" % text[:300])

    if not reply.get("ok"):
        raise UnityError(reply.get("error") or "Unity 返回失败")
    return reply.get("data")


# --------------------------------------------------------------------- tools


def tool_ping(_args):
    return rpc("ping", timeout=10)


def tool_status(_args):
    return rpc("status", timeout=10)


def tool_console(args):
    return rpc(
        "console",
        timeout=20,
        level=args.get("level") or "all",
        limit=int(args.get("limit") or 50),
        since=int(args.get("since") or 0),
        clear=1 if args.get("clear") else None,
    )


def tool_compile(args):
    timeout = float(args.get("timeout") or 180)
    settle = float(args.get("settle") or 6)
    paths = list(args.get("paths") or [])

    baseline_seq = None
    baseline_mtime = None
    try:
        status = rpc("status", timeout=10)
        baseline_seq = status.get("logSeq")
        baseline_mtime = status.get("scriptsMtime")
    except UnityError:
        pass

    imported = []
    try:
        imported = rpc("refresh", timeout=timeout, path=paths or None).get("imported") or []
    except UnityError:
        # 触发脚本编译时会发生域重载并断开连接，属正常现象
        pass

    start = time.time()
    deadline = start + timeout
    changed = False
    # 导入的是脚本就一定会触发编译，即使 scriptsMtime 还没变也要等下去
    expect_compile = any(p.endswith((".cs", ".asmdef")) for p in imported)
    quiet_until = start + (max(settle, 60) if expect_compile else settle)

    status = {}
    while time.time() < deadline:
        time.sleep(0.4)
        try:
            status = rpc("status", timeout=5)
        except UnityError:
            changed = True  # 域重载中
            continue

        if baseline_mtime is not None and status.get("scriptsMtime") != baseline_mtime:
            changed = True
        if status.get("isCompiling") or status.get("isUpdating"):
            changed = True
            continue
        if changed:
            break
        if time.time() > quiet_until:
            break

    errors = []
    if baseline_seq is not None:
        try:
            errors = rpc("console", timeout=20, since=baseline_seq, level="error", limit=200)
        except UnityError:
            errors = []

    entries = errors.get("entries", []) if isinstance(errors, dict) else []
    return {
        "compiled": changed,
        "imported": imported,
        "compileErrors": len(entries),
        "isCompiling": status.get("isCompiling"),
        "isUpdating": status.get("isUpdating"),
        "errors": [
            {"time": e.get("time"), "message": e.get("msg"), "stack": (e.get("stack") or "")[:600]}
            for e in entries
        ],
    }


def tool_editor_log(args):
    path = os.path.expanduser("~/Library/Logs/Unity/Editor.log")
    if not os.path.isfile(path):
        raise UnityError("找不到 Editor.log: %s" % path)

    lines = int(args.get("lines") or 200)
    needle = (args.get("filter") or "").strip()

    with open(path, "r", encoding="utf-8", errors="replace") as handle:
        tail = handle.readlines()[-max(lines * 20, 4000):]

    picked = [line.rstrip("\n") for line in tail if not needle or needle.lower() in line.lower()]
    picked = picked[-lines:] if lines > 0 else picked
    return {"path": path, "matched": len(picked), "lines": picked}


def tool_invoke(args):
    return rpc(
        "invoke",
        timeout=float(args.get("timeout") or 120),
        type=args.get("type"),
        method=args.get("method"),
        a=list(args.get("args") or []),
    )


def tool_menu(args):
    path = args.get("path")
    if not path:
        raise UnityError("缺少 path，例如 'Tools/MyTool/Run'")
    return rpc("menu", timeout=120, path=path)


def tool_open_scene(args):
    return rpc("scene", timeout=60, path=args.get("path") or "")


def tool_play(args):
    action = (args.get("action") or "play").lower()
    if action in ("play", "start"):
        rpc("play", timeout=30)
        return _wait_play(True, float(args.get("timeout") or 40))
    if action in ("stop", "exit"):
        rpc("stop", timeout=30)
        return _wait_play(False, float(args.get("timeout") or 40))
    if action in ("pause", "resume"):
        pause = action == "pause"
        rpc("pause", timeout=30, on=1 if pause else 0)
        return rpc("status", timeout=10)
    raise UnityError("action 只能是 play/stop/pause/resume")


def _wait_play(target, timeout):
    deadline = time.time() + timeout
    status = {}
    while time.time() < deadline:
        time.sleep(0.5)
        try:
            status = rpc("status", timeout=5)
        except UnityError:
            continue
        if status.get("isPlaying") is target:
            return status
    status.setdefault("note", "等待 Play 状态超时")
    return status


def tool_hierarchy(args):
    return rpc(
        "hierarchy",
        timeout=60,
        depth=int(args.get("depth") or 3),
        limit=int(args.get("limit") or 300),
    )


def tool_screenshot(args):
    data = rpc("screenshot", timeout=60)
    path = data.get("path")
    if path and os.path.isfile(path):
        data["sizeBytes"] = os.path.getsize(path)
        data["hint"] = "可用 read_file 直接查看该 PNG"
    return data


TOOLS = [
    {
        "name": "unity_status",
        "description": "查询 Unity 编辑器状态：版本、是否编译中、是否 Play、当前场景、日志序号。",
        "inputSchema": {"type": "object", "properties": {}, "additionalProperties": False},
    },
    {
        "name": "unity_compile",
        "description": (
            "导入改动并等待编译结束，返回本次新产生的编译错误（error CSxxxx 等）。"
            "改完脚本后用它确认是否通过；本工程关闭了 Auto Refresh，所以必须由它来触发导入。"
        ),
        "inputSchema": {
            "type": "object",
            "properties": {
                "paths": {
                    "type": "array",
                    "items": {"type": "string"},
                    "description": "只导入这些资源（如 'Assets/Editor/Foo.cs'）；省略则自动扫描改动的 .cs/.asmdef",
                },
                "timeout": {"type": "number", "description": "等待上限秒数，默认 180"},
                "settle": {"type": "number", "description": "无改动时最多等待几秒，默认 6"},
            },
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_console",
        "description": "读取 Unity Console 日志（含运行时异常），可按级别过滤或先清空。",
        "inputSchema": {
            "type": "object",
            "properties": {
                "level": {"type": "string", "enum": ["all", "error", "warning", "log"]},
                "limit": {"type": "number", "description": "最多返回条数，默认 50"},
                "since": {"type": "number", "description": "只返回 seq 大于该值的日志"},
                "clear": {"type": "boolean", "description": "读取前清空日志"},
            },
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_editor_log",
        "description": "读取 ~/Library/Logs/Unity/Editor.log 尾部，可按关键字过滤（可查域重载前的历史）。",
        "inputSchema": {
            "type": "object",
            "properties": {
                "lines": {"type": "number", "description": "返回行数，默认 200"},
                "filter": {"type": "string", "description": "子串过滤，如 'error' 或 'SerializeReference'"},
            },
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_invoke",
        "description": "反射调用任意静态方法（含私有），用于跑批处理/导入等自定义 Editor 逻辑。",
        "inputSchema": {
            "type": "object",
            "properties": {
                "type": {"type": "string", "description": "类型全名或简单名，如 'PinWorldMigrationExporter'"},
                "method": {"type": "string", "description": "静态方法名"},
                "args": {"type": "array", "items": {"type": "string"}, "description": "按签名顺序的字符串参数"},
                "timeout": {"type": "number"},
            },
            "required": ["type", "method"],
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_menu",
        "description": "执行编辑器菜单项，例如 'Tools/PinWorld MCP/Status'。",
        "inputSchema": {
            "type": "object",
            "properties": {"path": {"type": "string"}},
            "required": ["path"],
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_open_scene",
        "description": "打开场景（Assets 下的相对路径）；不传 path 则返回当前场景信息。",
        "inputSchema": {
            "type": "object",
            "properties": {"path": {"type": "string", "description": "如 Assets/scenes/Levels/Level1_Room.unity"}},
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_play",
        "description": "进入/退出 Play 模式或暂停，返回最终状态（Unity 会域重载，内部已做重连等待）。",
        "inputSchema": {
            "type": "object",
            "properties": {
                "action": {"type": "string", "enum": ["play", "stop", "pause", "resume"]},
                "timeout": {"type": "number", "description": "等待状态切换的秒数，默认 40"},
            },
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_hierarchy",
        "description": "导出当前场景的 GameObject 层级（路径、深度、激活状态、组件类型）。",
        "inputSchema": {
            "type": "object",
            "properties": {
                "depth": {"type": "number", "description": "最大深度，默认 3"},
                "limit": {"type": "number", "description": "最多节点数，默认 300"},
            },
            "additionalProperties": False,
        },
    },
    {
        "name": "unity_screenshot",
        "description": "Play 模式下截取游戏画面，保存为 PNG 并返回绝对路径（可再用 read_file 查看）。",
        "inputSchema": {"type": "object", "properties": {}, "additionalProperties": False},
    },
]

HANDLERS = {
    "unity_status": tool_status,
    "unity_compile": tool_compile,
    "unity_console": tool_console,
    "unity_editor_log": tool_editor_log,
    "unity_invoke": tool_invoke,
    "unity_menu": tool_menu,
    "unity_open_scene": tool_open_scene,
    "unity_play": tool_play,
    "unity_hierarchy": tool_hierarchy,
    "unity_screenshot": tool_screenshot,
}


# -------------------------------------------------------------------- server


class McpError(Exception):
    def __init__(self, code, message):
        Exception.__init__(self, message)
        self.code = code


def handle_initialize(params):
    requested = params.get("protocolVersion") or DEFAULT_PROTOCOL
    return {
        "protocolVersion": requested,
        "capabilities": {"tools": {"listChanged": False}},
        "serverInfo": {"name": SERVER_NAME, "version": SERVER_VERSION},
        "instructions": (
            "驱动本机 Unity 2020.3 编辑器（PinWorld 工程）。改完脚本后用 unity_compile 等编译结果，"
            "用 unity_console 看运行时异常，用 unity_play 进游戏并 unity_screenshot 看画面。"
        ),
    }


def handle_tools_call(params):
    name = params.get("name")
    arguments = params.get("arguments") or {}
    handler = HANDLERS.get(name)
    if handler is None:
        raise McpError(-32602, "未知工具: %s" % name)

    try:
        result = handler(arguments)
    except UnityError as exc:
        return {"content": [{"type": "text", "text": "ERROR: %s" % exc}], "isError": True}
    except Exception as exc:  # noqa: BLE001 - report everything to the model
        return {
            "content": [{"type": "text", "text": "ERROR: %s: %s" % (type(exc).__name__, exc)}],
            "isError": True,
        }

    text = result if isinstance(result, str) else json.dumps(result, ensure_ascii=False, indent=2)
    return {"content": [{"type": "text", "text": text}], "isError": False}


METHODS = {
    "initialize": handle_initialize,
    "ping": lambda _params: {},
    "tools/list": lambda _params: {"tools": TOOLS},
    "tools/call": handle_tools_call,
}


def dispatch(method, params):
    handler = METHODS.get(method)
    if handler is None:
        raise McpError(-32601, "不支持的方法: %s" % method)
    return handler(params or {})


def main():
    log("started, project=%s bridge=%s:%d" % (PROJECT_ROOT, HOST, PORT))
    for raw in sys.stdin:
        raw = raw.strip()
        if not raw:
            continue
        try:
            message = json.loads(raw)
        except ValueError:
            log("skip non-JSON line: %s" % raw[:200])
            continue

        if "id" not in message:
            continue  # notification (initialized / cancelled), nothing to answer

        response = {"jsonrpc": "2.0", "id": message["id"]}
        try:
            response["result"] = dispatch(message.get("method"), message.get("params"))
        except McpError as exc:
            response["error"] = {"code": exc.code, "message": str(exc)}
        except Exception as exc:  # noqa: BLE001
            response["error"] = {
                "code": -32603,
                "message": "%s: %s" % (type(exc).__name__, exc),
            }

        sys.stdout.write(json.dumps(response, ensure_ascii=False) + "\n")
        sys.stdout.flush()


if __name__ == "__main__":
    try:
        main()
    except (KeyboardInterrupt, BrokenPipeError):
        pass
