using UnityEngine;
using OnFire.Player;
using OnFire.CameraSystem;
using OnFire.Input;

namespace OnFire.Bootstrap
{
    /// <summary>
    /// Temporary scene bootstrap: creates a safe, non-combat greybox arena and a controllable capsule.
    /// Attach this component to an empty GameObject in a new Unity scene.
    /// </summary>
    public sealed class OnFireGreyboxBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnPlay = true;
        [SerializeField] private Vector2 arenaSize = new Vector2(70f, 70f);

        private void Start()
        {
            if (buildOnPlay) Build();
        }

        [ContextMenu("Build Greybox")]
        public void Build()
        {
            if (GameObject.Find("ONFIRE_Runtime_Arena") != null) return;

            var root = new GameObject("ONFIRE_Runtime_Arena");
            CreateBlock(root.transform, "Ground", new Vector3(0f, -0.5f, 0f),
                new Vector3(arenaSize.x, 1f, arenaSize.y));
            CreateBlock(root.transform, "North boundary", new Vector3(0f, 2f, arenaSize.y * 0.5f),
                new Vector3(arenaSize.x, 4f, 1f));
            CreateBlock(root.transform, "South boundary", new Vector3(0f, 2f, -arenaSize.y * 0.5f),
                new Vector3(arenaSize.x, 4f, 1f));
            CreateBlock(root.transform, "East boundary", new Vector3(arenaSize.x * 0.5f, 2f, 0f),
                new Vector3(1f, 4f, arenaSize.y));
            CreateBlock(root.transform, "West boundary", new Vector3(-arenaSize.x * 0.5f, 2f, 0f),
                new Vector3(1f, 4f, arenaSize.y));

            // Simple navigation landmarks; replace with authored art later.
            CreateBlock(root.transform, "Central platform", new Vector3(0f, 0.6f, 0f),
                new Vector3(8f, 1.2f, 8f));
            CreateBlock(root.transform, "Cover A", new Vector3(10f, 1f, 8f),
                new Vector3(4f, 2f, 2f));
            CreateBlock(root.transform, "Cover B", new Vector3(-11f, 1f, -7f),
                new Vector3(3f, 2f, 5f));

            var playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "ONFIRE_Player";
            playerObject.transform.position = new Vector3(0f, 1.1f, -12f);
            Destroy(playerObject.GetComponent<CapsuleCollider>());
            var controller = playerObject.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.42f;
            controller.center = new Vector3(0f, 0f, 0f);
            var motor = playerObject.AddComponent<OnFirePlayerMotor>();

            var cameraObject = new GameObject("ONFIRE_MainCamera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 500f;
            cameraObject.AddComponent<AudioListener>();
            var orbit = cameraObject.AddComponent<OnFireThirdPersonCamera>();
            orbit.SetTarget(playerObject.transform);
            motor.SetCameraTransform(cameraObject.transform);

            if (FindObjectOfType<Light>() == null)
            {
                var lightObject = new GameObject("ONFIRE_Sun");
                lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
            }

            var inputObject = new GameObject("ONFIRE_InputBridge");
            inputObject.AddComponent<OnFireMobileInputBridge>().Bind(motor, orbit);
            Debug.Log("ON FIRE greybox ready. Connect UI controls to OnFireMobileInputBridge.");
        }

        private static void CreateBlock(Transform parent, string objectName, Vector3 position, Vector3 scale)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = objectName;
            block.transform.SetParent(parent);
            block.transform.position = position;
            block.transform.localScale = scale;
        }
    }
}