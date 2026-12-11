using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PinWorld.Demo.EditorTools
{
    public static partial class PinWorldDemoSceneBuilder
    {
        /// <summary>吉萨关：光源 + 可旋转镜台 + 墓室石门。</summary>
        public static void BuildGizaScene()
        {
            if (!BeginScene()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("--- PinWorld Demo · Giza ---").transform;
            var cam = CreateCamera(root, new Vector3(0f, 7.6f, -7.2f), new Vector3(0.6f, 1.8f, 5.2f));
            var light = CreateLight(root);
            var ground = CreateGround(root, 28f, 4f);

            Box(root, "Tomb", new Vector3(5.6f, 2.3f, 7.4f), new Vector3(7f, 4.6f, 6f));
            var door = Box(root, "Door", new Vector3(5.6f, 1.3f, 4.32f), new Vector3(1.3f, 2.4f, 0.22f));
            var doorTarget = Empty(root, "DoorTarget", new Vector3(5.6f, 1.3f, 4.3f));

            var tomb = new List<Renderer>
            {
                Box(root, "TombInterior", new Vector3(5.6f, 1.3f, 6.7f), new Vector3(2.6f, 2f, 1.8f)).GetComponent<Renderer>(),
            };

            Box(root, "SourceStand", new Vector3(-7f, 0.6f, 1.6f), new Vector3(0.7f, 1.2f, 0.7f));
            var source = Sphere(root, "LightSource", new Vector3(-7f, 2.4f, 1.6f), Vector3.one * 0.75f);

            Cyl(root, "MirrorPedestal", new Vector3(-1.6f, 1.05f, 1.2f), new Vector3(0.9f, 1.05f, 0.9f));
            var pivot = Empty(root, "MirrorPivot", new Vector3(-1.6f, 2f, 1.2f));
            Box(pivot, "Mirror", Vector3.zero, new Vector3(2.2f, 1.5f, 0.14f));

            Box(root, "Obelisk_Left", new Vector3(-4.6f, 2.2f, 6.4f), new Vector3(0.8f, 4.4f, 0.8f));
            Box(root, "Obelisk_Right", new Vector3(10.4f, 2.2f, 2.4f), new Vector3(0.8f, 4.4f, 0.8f));

            var demo = root.gameObject.AddComponent<PinWorldDemoLightPath>();
            demo.viewCamera = cam;
            demo.ground = ground;
            demo.sun = light;
            demo.lightSource = source;
            demo.mirrorPivot = pivot;
            demo.doorTarget = doorTarget;
            demo.doorRenderer = door.GetComponent<Renderer>();
            demo.tombRenderers = tomb.ToArray();
            demo.startYaw = -40f;
            demo.pivot = new Vector3(0.6f, 1.8f, 5.2f);

            SaveScene(scene, GizaScenePath, "吉萨场景");
        }
    }
}
