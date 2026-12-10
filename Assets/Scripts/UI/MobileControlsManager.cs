using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Auto-detects mobile/handheld platforms, toggles on-screen touch controls via icon button,
    /// and forwards VirtualJoystick / HoldButton / Fire inputs to DroneController.
    /// </summary>
    public class MobileControlsManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DroneController droneController;
        [SerializeField] private GameObject mobileControlsPanel;
        [SerializeField] private VirtualJoystick joystick;
        [SerializeField] private HoldButton ascendButton;
        [SerializeField] private HoldButton descendButton;

        [Header("Behavior")]
        [SerializeField] private bool autoDetectMobileOnStart = true;

        private bool isMobileControlsVisible;

        private void Start()
        {
            if (autoDetectMobileOnStart)
            {
                isMobileControlsVisible = Application.isMobilePlatform
                                       || SystemInfo.deviceType == DeviceType.Handheld;
            }
            else
            {
                isMobileControlsVisible = false;
            }

            ApplyVisibility();
        }

        private void Update()
        {
            if (droneController == null) return;

            if (!isMobileControlsVisible)
            {
                droneController.SetMobileInput(0f, 0f, 0f);
                return;
            }

            float forward = joystick != null ? joystick.Vertical : 0f;
            float yaw = joystick != null ? joystick.Horizontal : 0f;

            float vertical = 0f;
            if (ascendButton != null && ascendButton.IsPressed) vertical += 1f;
            if (descendButton != null && descendButton.IsPressed) vertical -= 1f;

            droneController.SetMobileInput(forward, yaw, vertical);
        }

        public void ToggleMobileControls()
        {
            isMobileControlsVisible = !isMobileControlsVisible;
            ApplyVisibility();

            if (!isMobileControlsVisible && droneController != null)
            {
                droneController.SetMobileInput(0f, 0f, 0f);
            }
        }

        public void OnFireButtonPressed()
        {
            if (droneController != null)
            {
                droneController.TriggerMobileFire();
            }
        }

        private void ApplyVisibility()
        {
            if (mobileControlsPanel != null)
            {
                mobileControlsPanel.SetActive(isMobileControlsVisible);
            }
        }
    }
}
