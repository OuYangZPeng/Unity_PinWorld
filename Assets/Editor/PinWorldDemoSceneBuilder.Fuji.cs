using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PinWorld.Demo.EditorTools
{
    public static partial class PinWorldDemoSceneBuilder
    {
        /// <summary>富士山关：3 槽 + 3 物件 + 3 条独立水道 + 五重塔。</summary>
        public static void BuildFujiScene()
        {
            if (!BeginScene()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("--- PinWorld Demo · Fuji ---").transform;
            var cam = CreateCamera(root, new Vector3(0f, 10.5f, -9.5f), new Vector3(0.8f, 0.5f, 4.6f));
            var light = CreateLight(root);
            var ground = CreateGround(root, 26f, 5f);

            var socketsRoot = new GameObject("Sockets").transform;
            socketsRoot.SetParent(root, false);
            var sockets = new List<Transform>();
            for (int i = 0; i < 3; i++)
            {
                var socket = Empty(socketsRoot, "Socket_" + i, new Vector3(-3.6f + i * 3.6f, 0.5f, 0f));
                Cyl(socket, "Ring", new Vector3(0f, -0.42f, 0f), new Vector3(2.6f, 0.08f, 2.6f));
                Cyl(socket, "Notch", new Vector3(0f, -0.34f, 0f), new Vector3(1.5f, 0.05f, 1.5f));
                sockets.Add(socket);
            }

            var piecesRoot = new GameObject("Pieces").transform;
            piecesRoot.SetParent(root, false);
            Box(piecesRoot, "Shelf", new Vector3(7.6f, 0.15f, 0f), new Vector3(2.6f, 0.3f, 6.4f));
            var pieces = new List<Transform>
            {
                Box(piecesRoot, "Piece_0_Cube", new Vector3(7.6f, 0.55f, -2f), Vector3.one),
                Sphere(piecesRoot, "Piece_1_Sphere", new Vector3(7.6f, 0.55f, 0f), Vector3.one),
                Cyl(piecesRoot, "Piece_2_Cylinder", new Vector3(7.6f, 0.55f, 2f), new Vector3(0.9f, 0.55f, 0.9f)),
            };

            var channels = new List<Transform>();
            for (int c = 0; c < 3; c++)
            {
                var channelRoot = Empty(root, "Channel_" + c, Vector3.zero);
                Vector3[] nodes = BuildFujiPath(c);
                for (int i = 0; i < nodes.Length; i++)
                {
                    var seg = Box(channelRoot, "Seg_" + c + "_" + i, nodes[i], new Vector3(1.15f, 0.16f, 1.75f));
                    Vector3 dir = i < nodes.Length - 1 ? nodes[i + 1] - nodes[i] : nodes[i] - nodes[i - 1];
                    seg.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
                }
                channels.Add(channelRoot);
            }

            var pagoda = Empty(root, "Pagoda", new Vector3(0f, 0f, 10.9f));
            var sink = new List<Renderer>
            {
                Box(pagoda, "Base", new Vector3(0f, 0.4f, 0f), new Vector3(3.4f, 0.8f, 3.4f)).GetComponent<Renderer>(),
                Box(pagoda, "Body1", new Vector3(0f, 1.6f, 0f), new Vector3(2.3f, 1.6f, 2.3f)).GetComponent<Renderer>(),
                Box(pagoda, "Roof1", new Vector3(0f, 2.55f, 0f), new Vector3(3.1f, 0.3f, 3.1f)).GetComponent<Renderer>(),
                Box(pagoda, "Body2", new Vector3(0f, 3.2f, 0f), new Vector3(1.6f, 1f, 1.6f)).GetComponent<Renderer>(),
                Box(pagoda, "Roof2", new Vector3(0f, 3.85f, 0f), new Vector3(2.3f, 0.26f, 2.3f)).GetComponent<Renderer>(),
            };

            Sphere(root, "Fuji", new Vector3(0f, -2.6f, 24f), new Vector3(26f, 12f, 22f));

            var demo = root.gameObject.AddComponent<PinWorldDemoColorChain>();
            demo.viewCamera = cam;
            demo.ground = ground;
            demo.sun = light;
            demo.sockets = sockets.ToArray();
            demo.pieces = pieces.ToArray();
            demo.channelRoots = channels.ToArray();
            demo.sinkRenderers = sink.ToArray();
            demo.pivot = new Vector3(1.0f, 0.6f, 5.0f);

            SaveScene(scene, FujiScenePath, "富士山场景");
        }

        static Vector3[] BuildFujiPath(int chain)
        {
            float[] xs = { -3.6f, 0f, 3.6f };
            float x0 = xs[chain];
            float dir = chain == 1 ? 0f : Mathf.Sign(x0);
            return new[]
            {
                new Vector3(x0, 0.1f, 1.5f),
                new Vector3(x0 - dir * 0.4f, 0.1f, 3.2f),
                new Vector3(x0 - dir * 1.1f, 0.1f, 5.0f),
                new Vector3(x0 - dir * 1.9f, 0.1f, 6.8f),
                new Vector3(x0 - dir * 2.7f, 0.1f, 8.4f),
                new Vector3(x0 - dir * 3.3f, 0.1f, 9.9f),
            };
        }
    }
}
