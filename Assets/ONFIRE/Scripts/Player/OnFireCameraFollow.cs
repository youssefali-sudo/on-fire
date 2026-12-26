using UnityEngine;

namespace OnFire.Player
{
    /// <summary>Simple third-person follow camera for the first playable scene.</summary>
    public sealed class OnFireCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -6.5f);
        [SerializeField, Min(0.1f)] private float followSharpness = 10f;
        [SerializeField, Min(0f)] private float lookHeight = 1.5f;

        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.TransformPoint(offset);
            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, blend);
            Vector3 focus = target.position + Vector3.up * lookHeight;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(focus - transform.position, Vector3.up), blend);
        }
    }
}
