using UnityEditor.SceneManagement;
using UnityEngine;

namespace PinWorld.Demo.EditorTools
{
    public static partial class PinWorldDemoSceneBuilder
    {
        /// <summary>地球 hub 场景：相机 + 地球 + 灯光（钉子与贴图由运行时生成）。</summary>
        public static void BuildEarthHubScene()
        {
            if (!BeginScene()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("--- PinWorld Demo Hub ---").transform;
            var cam = CreateCamera(root, new Vector3(0f, 0.6f, -11f), new Vector3(0f, 0.6f, 0f));
            cam.backgroundColor = new Color(0.04f, 0.06f, 0.10f);
            cam.fieldOfView = 40f;

            var light = CreateLight(root);
            light.transform.rotation = Quaternion.Euler(34f, -26f, 0f);
            light.intensity = 1.15f;

            var earth = Sphere(root, "Earth", new Vector3(0f, 0.6f, 0f), Vector3.one * 7.2f);

            var hub = root.gameObject.AddComponent<PinWorldDemoHub>();
            hub.viewCamera = cam;
            hub.earth = earth;
            hub.earthRadius = 3.6f;

            SaveScene(scene, HubScenePath, "地球 hub 场景");
        }
    }
}
