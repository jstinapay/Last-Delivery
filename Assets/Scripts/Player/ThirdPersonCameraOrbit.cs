using LastDelivery.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Player
{
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(PlayerInput))]
    public sealed class ThirdPersonCameraOrbit : MonoBehaviour
    {
        [SerializeField] private Transform orbitTarget;
        [SerializeField, Min(0f)] private float degreesPerPixel = 0.16f;
        [SerializeField, Min(0f)] private float responsiveness = 23f;
        [SerializeField, Range(-85f, 0f)] private float minimumPitch = -30f;
        [SerializeField, Range(0f, 85f)] private float maximumPitch = 65f;

        private PlayerInput input;
        private InputAction look;
        private float yaw;
        private float pitch;
        private bool captureRequested = true;

        private void Start()
        {
            input = GetComponent<PlayerInput>();
            look = input.actions.FindAction("Player/Look", throwIfNotFound: true);
            Vector3 angles = orbitTarget.localEulerAngles;
            yaw = angles.y;
            pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), minimumPitch, maximumPitch);
            ApplyCursorMode(Application.isFocused);
        }

        private void Update()
        {
            if (Time.timeScale == 0f || !input.inputIsActive)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                captureRequested = false;
                ApplyCursorMode(false);
            }
            else if (Mouse.current?.leftButton.wasPressedThisFrame == true && Cursor.lockState != CursorLockMode.Locked)
            {
                captureRequested = true;
                ApplyCursorMode(Application.isFocused);
            }

            if (Cursor.lockState != CursorLockMode.Locked)
                return;

            Vector2 delta = look.ReadValue<Vector2>() * (degreesPerPixel * GameSettings.LookSensitivity);
            yaw = Mathf.Repeat(yaw + delta.x, 360f);
            pitch = Mathf.Clamp(pitch - delta.y, minimumPitch, maximumPitch);

            Quaternion desiredRotation = Quaternion.Euler(pitch, yaw, 0f);
            float blend = 1f - Mathf.Exp(-responsiveness * Time.unscaledDeltaTime);
            orbitTarget.localRotation = Quaternion.Slerp(orbitTarget.localRotation, desiredRotation, blend);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (isActiveAndEnabled && look != null)
                ApplyCursorMode(focused);
        }

        public void ResumeFromRide()
        {
            yaw = 0f;
            pitch = 12f;
            orbitTarget.localRotation = Quaternion.Euler(pitch, yaw, 0f);
            enabled = true;
            ApplyCursorMode(Application.isFocused);
        }

        private void OnDisable()
        {
            if (look != null)
                ApplyCursorMode(false);
        }

        public void RefreshCursor() => ApplyCursorMode(Application.isFocused);

        private void ApplyCursorMode(bool focused)
        {
            bool capture = focused && captureRequested && Time.timeScale > 0f && input.inputIsActive;
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }
    }
}
