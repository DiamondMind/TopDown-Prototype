using UnityEngine;
using UnityEngine.InputSystem;

namespace DiamondMind.TopDownPrototype.Player
{
    public class TopDownCamera : MonoBehaviour
    {
        [SerializeField] private PlayerInput _playerInput;

        [Header("---------- Target ----------")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Vector3 offset = new Vector3(0, 10, -10);

        [Header("---------- Mouse Look ----------")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float rotationSmoothTime = 0.12f;

        [Header("---------- Camera Zoom ----------")]
        [SerializeField] private float zoomSpeed = 5f;
        [Tooltip("How fast zoom interpolates")]
        [SerializeField] private float zoomSmooth = 10f;
        [SerializeField] private float startZoom = 10f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 15f;

        [Header("---------- Screen Shake ----------")]
        [SerializeField] private float shakeIntensity = 0.2f;
        [SerializeField] private float shakeDuration = 0.75f;
        [SerializeField] private float shakeDampening = 1.5f;

        private InputAction _lookAction;
        private InputAction _zoomAction;

        private Vector2 rotation;
        private Vector2 currentRotation;
        private Vector2 rotationVelocity;

        private float targetZoom;
        private float currentZoom;

        private float shakeTimer;

        private void Awake()
        {
            if (_playerInput == null)
                _playerInput = FindFirstObjectByType<PlayerInput>();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            _lookAction = _playerInput.actions[StaticStrings.LookInputAction];
            _zoomAction = _playerInput.actions[StaticStrings.ScrollWheelInputAction];
            _zoomAction.performed += ScrollWheel;

            // Initialize currentRotation with player initial y rotation
            if (playerTransform != null)
            {
                rotation = new Vector2(playerTransform.localRotation.eulerAngles.y, 0f);
                currentRotation = rotation;
            }

            targetZoom = startZoom;
            currentZoom = startZoom;

        }

        private void OnDisable()
        {
            _zoomAction.performed -= ScrollWheel;
        }

        private void ScrollWheel(InputAction.CallbackContext context)
        {
            Vector2 scrollDelta = context.ReadValue<Vector2>();
            float scroll = scrollDelta.y;

            targetZoom -= scroll * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        private void LateUpdate()
        {
            if (playerTransform == null)
                return;

            // ----- Mouse Look (rotates the player) -----
            Vector2 lookInput = _lookAction.ReadValue<Vector2>();
            rotation.x += lookInput.x * mouseSensitivity;
            currentRotation = Vector2.SmoothDamp(currentRotation, rotation, ref rotationVelocity, rotationSmoothTime);
            playerTransform.localRotation = Quaternion.Euler(0f, currentRotation.x, 0f);

            // ----- Smooth Zooming -----
            currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.deltaTime * zoomSmooth);

            // ----- Camera Follow -----
            Vector3 targetPosition = playerTransform.position + offset.normalized * currentZoom;

            // ----- Screen Shake -----
            if (shakeTimer > 0)
            {
                targetPosition += Random.insideUnitSphere * shakeIntensity;
                // Use unscaledDeltaTime so it ignores timeScale
                shakeTimer -= Time.unscaledDeltaTime * shakeDampening;
                
                if (shakeTimer <= 0)
                    shakeTimer = 0;
            }

            transform.position = targetPosition;
        }

        /// <summary>
        /// Triggers a camera shake
        /// </summary>
        public void Shake()
        {
            shakeTimer = shakeDuration;
        }

    }
}
