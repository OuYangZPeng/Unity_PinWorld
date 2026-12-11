using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PinWorld.Demo.EditorTools
{
    public static partial class PinWorldDemoSceneBuilder
    {
        /// <summary>圣托里尼关：白墙 + 三扇帘子 + 帘后彩色窗 + 蓝顶 + 海。</summary>
        public static void BuildSantoriniScene()
        {
            if (!BeginScene()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("--- PinWorld Demo · Santorini ---").transform;
            var cam = CreateCamera(root, new Vector3(0f, 6.4f, -6.8f), new Vector3(0f, 1.9f, 6.2f));
            var light = CreateLight(root);
            var ground = CreateGround(root, 26f, 6f);

            float wallZ = 6.4f, wallDepth = 0.7f;
            var wall = new List<Renderer>();

            float[] pillars = { -5.4f, -1.8f, 1.8f, 5.4f };
            for (int i = 0; i < pillars.Length; i++)
                wall.Add(Box(root, "Pillar_" + i, new Vector3(pillars[i], 1.9f, wallZ), new Vector3(1.2f, 3.8f, wallDepth))
                    .GetComponent<Renderer>());
            wall.Add(Box(root, "Lintel", new Vector3(0f, 4.1f, wallZ), new Vector3(12.6f, 1f, wallDepth)).GetComponent<Renderer>());
            wall.Add(Box(root, "Sill", new Vector3(0f, 0.3f, wallZ), new Vector3(12.6f, 0.6f, wallDepth)).GetComponent<Renderer>());

            var reveals = new List<Renderer>();
            var curtains = new List<Transform>();
            float[] windows = { -3.6f, 0f, 3.6f };
            for (int w = 0; w < windows.Length; w++)
            {
                reveals.Add(Box(root, "Reveal_" + w, new Vector3(windows[w], 1.95f, wallZ + 0.35f),
                    new Vector3(2.35f, 2.6f, 0.18f)).GetComponent<Renderer>());

                var curtain = Empty(root, "Curtain_" + w, new Vector3(windows[w], 1.95f, wallZ - 0.42f));
                for (int s = 0; s < 7; s++)
                    Box(curtain, "Slat_" + s, new Vector3(0f, -1.2f + s * 0.4f, 0f), new Vector3(2.35f, 0.3f, 0.14f));
                curtains.Add(curtain);
            }

            var domes = new List<Renderer>
            {
                Sphere(root, "Dome", new Vector3(0f, 4.95f, wallZ), new Vector3(3.4f, 2.2f, 3.4f)).GetComponent<Renderer>(),
                Sphere(root, "Dome_Left", new Vector3(-6.4f, 4.4f, wallZ + 1.4f), new Vector3(2.2f, 1.5f, 2.2f)).GetComponent<Renderer>(),
                Sphere(root, "Dome_Right", new Vector3(6.4f, 4.4f, wallZ + 1.4f), new Vector3(2.2f, 1.5f, 2.2f)).GetComponent<Renderer>(),
            };

            var sea = new List<Renderer>
            {
                Box(root, "Sea", new Vector3(0f, 6f, 24f), new Vector3(46f, 12f, 0.2f)).GetComponent<Renderer>(),
            };

            var demo = root.gameObject.AddComponent<PinWorldDemoShutter>();
            demo.viewCamera = cam;
            demo.ground = ground;
            demo.sun = light;
            demo.curtains = curtains.ToArray();
            demo.reveals = reveals.ToArray();
            demo.wallRenderers = wall.ToArray();
            demo.domeRenderers = domes.ToArray();
            demo.seaRenderers = sea.ToArray();
            demo.slideAxis = Vector3.right;
            demo.travel = 1.9f;
            demo.pivot = new Vector3(0f, 1.9f, 6.2f);

            SaveScene(scene, SantoriniScenePath, "圣托里尼场景");
        }
    }
}
