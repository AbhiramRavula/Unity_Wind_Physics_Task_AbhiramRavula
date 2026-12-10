using UnityEngine;
using UnityEngine.EventSystems;

namespace DroneCombat
{
    /// <summary>
    /// On-screen virtual joystick for mobile touch flight (X = Yaw, Y = Forward/Back).
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] [Range(0.2f, 1.2f)] private float handleRange = 1f;
        [SerializeField] [Range(0f, 0.3f)] private float deadZone = 0.08f;

        public Vector2 Direction { get; private set; }
        public float Horizontal => Direction.x;
        public float Vertical => Direction.y;

        private Canvas parentCanvas;
        private Camera uiCamera;

        private void Awake()
        {
            parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                uiCamera = parentCanvas.worldCamera;
            }
        }

        private void OnDisable()
        {
            ResetJoystick();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, uiCamera, out Vector2 localPoint))
            {
                Vector2 radius = background.sizeDelta * 0.5f;
                Vector2 normalized = new Vector2(
                    radius.x > 0f ? localPoint.x / radius.x : 0f,
                    radius.y > 0f ? localPoint.y / radius.y : 0f
                );

                if (normalized.magnitude > 1f)
                {
                    normalized = normalized.normalized;
                }

                Direction = normalized.magnitude < deadZone ? Vector2.zero : normalized;
                handle.anchoredPosition = Direction * (radius * handleRange);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetJoystick();
        }

        private void ResetJoystick()
        {
            Direction = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }
    }
}
