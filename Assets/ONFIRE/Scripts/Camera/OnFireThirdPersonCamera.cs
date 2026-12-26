using UnityEngine;

namespace OnFire.CameraSystem
{
    /// <summary>Simple orbit camera for the first playable greybox. Drag input is supplied by UI.</summary>
    public sealed class OnFireThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float distance = 5.5f;
        [SerializeField] private float height = 1.5f;
        [SerializeField] private float sensitivity = 0.18f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private float smooth = 14f;

        private float yaw;
        private float pitch = 12f;
        private Vector2 lookInput;

        public void SetTarget(Transform value) => target = value;
        public void AddLookInput(Vector2 delta) => lookInput += delta;

        private void LateUpdate()
        {
            if (target == null) return;

            yaw += lookInput.x * sensitivity;
            pitch = Mathf.Clamp(pitch - lookInput.y * sensitivity, minPitch, maxPitch);
            lookInput = Vector2.zero;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + Vector3.up * height;
            Vector3 desired = focus - rotation * Vector3.forward * distance;

            transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, smooth * Time.deltaTime);
        }
    }
}