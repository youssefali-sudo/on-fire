using UnityEngine;
using UnityEngine.EventSystems;

namespace OnFire.Player
{
    /// <summary>Attach to a UI joystick background with a child handle RectTransform.</summary>
    public sealed class OnFireMobileJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField, Min(10f)] private float handleRange = 65f;
        [SerializeField] private OnFirePlayerMotor player;
        private RectTransform area;
        private Vector2 input;

        private void Awake() => area = transform as RectTransform;

        public void SetPlayer(OnFirePlayerMotor value) => player = value;

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (area == null || handle == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;

            Vector2 half = area.rect.size * 0.5f;
            Vector2 normalized = new Vector2(
                half.x > 0f ? local.x / half.x : 0f,
                half.y > 0f ? local.y / half.y : 0f);
            input = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = input * handleRange;
            if (player != null) player.SetMoveInput(input);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            input = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (player != null) player.SetMoveInput(Vector2.zero);
        }
    }
}
