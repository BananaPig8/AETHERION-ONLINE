using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Aetherion.Characters;
using Aetherion.CameraSystem;

namespace Aetherion.EditorTools
{
    public static class CreateMovementScene
    {
        [MenuItem("Tools/Aetherion/Create movement test scene")]
        public static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0, -0.5f, 0);
            ground.transform.localScale = new Vector3(40, 1, 40);
            var player = new GameObject("Player");
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f; cc.radius = 0.4f; cc.center = Vector3.up;
            player.transform.position = new Vector3(0, 0.1f, 0);
            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Placeholder visual";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = Vector3.up;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            player.AddComponent<PlayerMotor>();
            var input = player.AddComponent<LocalPlayerInput>();
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            var orbit = cameraObject.AddComponent<OrbitCamera>();
            orbit.Target = player;
            input.View = orbit;
            var light = new GameObject("Directional Light");
            light.AddComponent<Light>().type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            for (int i = 0; i < 3; i++)
            {
                var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obstacle.transform.position = new Vector3(4 + i * 3, 0.5f, 5);
            }
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
    }
}
