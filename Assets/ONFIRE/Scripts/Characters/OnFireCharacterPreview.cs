using UnityEngine;

namespace ONFIRE.Characters
{
    public class OnFireCharacterPreview : MonoBehaviour
    {
        [SerializeField] private Transform previewRoot;
        [SerializeField] private float rotationSpeed = 24f;
        [SerializeField] private bool rotate = true;

        public void SetTarget(Transform target) => previewRoot = target;
        public void SetRotation(bool enabled) => rotate = enabled;

        private void Update()
        {
            if (rotate && previewRoot != null)
                previewRoot.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }
    }
}