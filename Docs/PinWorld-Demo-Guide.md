# PinWorld M0 灰盒 Demo · 运行说明

## 怎么跑

1. 打开 Unity 工程，菜单 `Tools/PinWorld Demo/Play Demo From Hub`，编辑器会自动打开地球 hub 并进入 Play。
2. 手动方式：打开 `Assets/scenes/Demo_Hub_Earth.unity`，点 Play。
3. 关卡场景：`Assets/scenes/Demo_ColorChain_Graybox.unity`（可直接打开单独试关卡）。

场景重建（改了构建器以后才需要）：
`Tools/PinWorld Demo/Build All Demo Scenes`
`Tools/PinWorld Demo/Add Demo Scene To Build Settings`

## 操作

| 场景 | 操作 |
|---|---|
| 地球 hub | 左键拖动旋转地球，滚轮缩放，点击发亮的钉子进入；`1` 直接进 demo 关；右下角可重置进度 |
| 关卡 | 左键拖动物件放进**同色**凹槽，右键/中键转视角，滚轮缩放，`Esc` 返回 hub |
| 结算 | 通关后弹出明信片面板：`返回地球` / `再玩一次` |

## 这一版实现了什么

- **地球 hub**：可旋转地球 + 3 根钉子（1 根可玩、2 根锁定），顶部进度条按已完成关卡数染色，钉子通关后变成本关主色。
- **关卡玩法**：3 件物件必须放进同色凹槽（放错会弹回并提示），放对后一颗颜料球从凹槽出发，沿 7 段水道逐段蔓延。
- **颜色链**：每颗颜料带自己的颜色，水道逐段混色；3 条链全部抵达汇点（五重塔）后，塔体渐变成本关混色。
- **世界复苏**：地面、环境光、太阳色温、天空底色按 `0.45×水道进度 + 0.55×颜料抵达进度` 从灰阶渐变到彩色。
- **结算与存档**：明信片文案取自关卡注册表；通关写 `PlayerPrefs["PinWorld.Demo.Completed.<id>"]`，返回 hub 后钉子点亮。
- **场景流转**：`PinWorldDemoFlow` 负责淡出 → 切场景 → 淡入，跨场景常驻。

## 代码位置

| 文件 | 职责 |
|---|---|
| `Assets/Scripts/Demo/PinWorldDemoLevels.cs` | 关卡注册表（id / 标题 / 场景 / 钉子朝向 / 主色 / 明信片文案）+ 进度存档 |
| `Assets/Scripts/Demo/PinWorldDemoFlow.cs` | 淡入淡出与场景跳转 |
| `Assets/Scripts/Demo/PinWorldDemoHub.cs` | 地球旋转、钉子生成与点击、进度 HUD、钉子标签 |
| `Assets/Scripts/Demo/PinWorldDemoColorChain.cs` | 关卡玩法：拖放匹配、颜料链、混色、世界复苏、明信片结算 |
| `Assets/Editor/PinWorldDemoSceneBuilder.cs` | 两个 demo 场景的一键构建（几何、相机、灯光、引用） |
| `Assets/Editor/PinWorldDemoSmokeTest.cs` | Play 模式自测探针（供 MCP `unity_invoke` 调用） |

## 自动化自测

在 Play 模式下用 MCP 调用：

```
PinWorldDemoSmokeTest/Step        # 放下一件物件（依次放对）
PinWorldDemoSmokeTest/Advance 8   # 手动快进 8 秒（后台运行时帧循环不推进）
PinWorldDemoSmokeTest/State
PinWorldDemoSmokeTest/HubState
```

上次验证结果：`placed=3/3 runs=3/3 coloredSeg=7/7 world=100% complete=True`，hub 侧 `pins=3 completed=1/1`。

## 已知限制

- 只有 1 关可玩，另外 2 关在注册表里标记 `playable = false`，点击只会提示未开放。
- 全部使用 Unity 原生几何体的灰盒，没有美术资源；`palette` 只区分颜色，没有形状/材质差异。
- 没有音效、没有手柄支持、没有色盲配色方案。
- 编辑器失焦时游戏帧循环不推进，自动化测试必须用 `Advance` 手动快进。
- 相机为固定俯视轨道，没有做碰撞避让。
