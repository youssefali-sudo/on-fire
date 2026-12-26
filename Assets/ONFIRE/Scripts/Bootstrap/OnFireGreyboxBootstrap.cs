using UnityEngine;
using OnFire.Player;
using OnFire.CameraSystem;
using OnFire.Input;
using OnFire.World;

namespace OnFire.Bootstrap
{
    /// <summary>Builds the first ON FIRE island test scene at runtime.</summary>
    public sealed class OnFireGreyboxBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnPlay = true;

        private void Start()
        {
            if (buildOnPlay) Build();
        }

        [ContextMenu("Build ON FIRE Island Test")]
        public void Build()
        {
            if (GameObject.Find("ONFIRE_Runtime_World") != null) return;

            var world = new GameObject("ONFIRE_Runtime_World");
            world.AddComponent<OnFireWorldBlockout>();

            var playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "ONFIRE_Player";
            playerObject.transform.position = new Vector3(0f, 9f, -12f);
            Destroy(playerObject.GetComponent<CapsuleCollider>());

            var controller = playerObject.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.42f;
            controller.center = Vector3.zero;

            var motor = playerObject.AddComponent<OnFirePlayerMotor>();
            var health = playerObject.AddComponent<OnFireHealth>();

            var cameraObject = new GameObject("ONFIRE_MainCamera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 12f, -19f);
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            var orbit = cameraObject.AddComponent<OnFireThirdPersonCamera>();
            orbit.SetTarget(playerObject.transform);
            motor.SetCameraTransform(cameraObject.transform);

            if (FindObjectOfType<Light>() == null)
            {
                var lightObject = new GameObject("ONFIRE_Sun");
                lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.15f;
            }

            var inputObject = new GameObject("ONFIRE_InputBridge");
            inputObject.AddComponent<OnFireMobileInputBridge>().Bind(motor, orbit);

            Debug.Log("ON FIRE island test scene created. Use WASD + Space + Shift in Editor; connect touch UI through OnFireMobileInputBridge.");
        }
    }
}