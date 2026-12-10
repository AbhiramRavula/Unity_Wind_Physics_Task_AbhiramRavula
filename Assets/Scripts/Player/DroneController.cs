using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Controls player drone flight (W/S forward/back, A/D yaw, Q ascend, E descend)
    /// with realistic inertia, pitch/roll banking, hover bobbing, rotor spin,
    /// and crosshair-aimed missile firing (Spacebar).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class DroneController : MonoBehaviour
    {
        [Header("Movement & Inertia Settings")]
        [SerializeField] private float moveSpeed = 14f;
        [SerializeField] private float verticalSpeed = 9f;
        [SerializeField] private float yawSpeed = 100f;
        [SerializeField] private float movementSmoothing = 4f;
        [SerializeField] private float yawSmoothing = 8f;
        [SerializeField] private float minAltitude = 1.2f;
        [SerializeField] private float maxAltitude = 35f;

        [Header("Quadcopter Visual Feel")]
        [SerializeField] private Transform visualModel;
        [SerializeField] private float maxPitchTilt = 14f;
        [SerializeField] private float maxRollTilt = 18f;
        [SerializeField] private float tiltSmoothing = 6f;
        [SerializeField] private float hoverBobAmplitude = 0.06f;
        [SerializeField] private float hoverBobFrequency = 2.2f;

        [Header("Rotors (Optional)")]
        [SerializeField] private Transform[] rotors;
        [SerializeField] private Vector3 rotorSpinAxis = Vector3.up;
        [SerializeField] private float idleRotorSpeed = 650f;
        [SerializeField] private float boostRotorSpeed = 1150f;

        [Header("Weapon Settings")]
        [SerializeField] private GameObject missilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireCooldown = 0.4f;

        [Header("Audio & VFX")]
        [SerializeField] private AudioSource engineAudioSource;
        [SerializeField] private AudioSource sfxAudioSource;
        [SerializeField] private AudioClip missileFireClip;
        [SerializeField] private ParticleSystem[] thrusterParticles;

        private Rigidbody rb;
        private Vector3 currentVelocity;
        private float currentYawAngle;
        private float currentYawRate;
        private float currentPitchAngle;
        private float currentRollAngle;
        private float forwardInput;
        private float verticalInput;
        private float yawInput;
        private float mobileForwardInput;
        private float mobileVerticalInput;
        private float mobileYawInput;
        private Vector3 visualInitialLocalPos;
        private float nextFireTime;
        private bool controlsEnabled = true;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            currentYawAngle = transform.eulerAngles.y;

            if (visualModel == transform)
            {
                Debug.LogWarning("[DroneController] Visual Model cannot be the root PlayerDrone Transform. Clearing reference to prevent locking movement.");
                visualModel = null;
            }

            if (visualModel != null)
            {
                visualInitialLocalPos = visualModel.localPosition;
            }
        }

        private void Update()
        {
            if (!controlsEnabled)
            {
                return;
            }

            if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
            {
                return;
            }

            ReadMovementInputs();
            HandleFiring();
            UpdateVisualFeel();
            UpdateRotors();
            UpdateAudioAndVFX();
        }

        private void FixedUpdate()
        {
            if (!controlsEnabled || (GameManager.Instance != null && !GameManager.Instance.IsGameActive))
            {
                rb.linearVelocity = Vector3.zero;
                return;
            }

            HandleYawFixed();
            HandleMovementFixed();
        }

        public void SetControlsEnabled(bool enabled)
        {
            controlsEnabled = enabled;
            if (enabled)
            {
                currentYawAngle = transform.eulerAngles.y;
                currentPitchAngle = 0f;
                currentRollAngle = 0f;
            }
            else if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                currentVelocity = Vector3.zero;
                currentYawRate = 0f;
                currentPitchAngle = 0f;
                currentRollAngle = 0f;
            }
        }

        public void SetMobileInput(float forward, float yaw, float vertical)
        {
            mobileForwardInput = Mathf.Clamp(forward, -1f, 1f);
            mobileYawInput = Mathf.Clamp(yaw, -1f, 1f);
            mobileVerticalInput = Mathf.Clamp(vertical, -1f, 1f);
        }

        public void TriggerMobileFire()
        {
            if (!controlsEnabled) return;
            if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;

            if (Time.time >= nextFireTime)
            {
                FireMissile();
                nextFireTime = Time.time + fireCooldown;
            }
        }

        private void ReadMovementInputs()
        {
            float kbForward = 0f;
            if (Input.GetKey(KeyCode.W)) kbForward += 1f;
            if (Input.GetKey(KeyCode.S)) kbForward -= 1f;

            float kbVertical = 0f;
            if (Input.GetKey(KeyCode.Q)) kbVertical += 1f; // Q = Ascend
            if (Input.GetKey(KeyCode.E)) kbVertical -= 1f; // E = Descend

            float kbYaw = 0f;
            if (Input.GetKey(KeyCode.A)) kbYaw -= 1f;
            if (Input.GetKey(KeyCode.D)) kbYaw += 1f;

            forwardInput = Mathf.Clamp(kbForward + mobileForwardInput, -1f, 1f);
            verticalInput = Mathf.Clamp(kbVertical + mobileVerticalInput, -1f, 1f);
            yawInput = Mathf.Clamp(kbYaw + mobileYawInput, -1f, 1f);
        }

        private void HandleYawFixed()
        {
            float targetYawRate = yawInput * yawSpeed;
            currentYawRate = Mathf.Lerp(currentYawRate, targetYawRate, yawSmoothing * Time.fixedDeltaTime);
            currentYawAngle += currentYawRate * Time.fixedDeltaTime;

            Quaternion flatYaw = Quaternion.Euler(0f, currentYawAngle, 0f);
            Vector3 flatForward = flatYaw * Vector3.forward;

            // Compute pitch (W/S) and roll/bank (A/D) angles
            float forwardSpeedRatio = Mathf.Clamp(Vector3.Dot(currentVelocity, flatForward) / moveSpeed, -1f, 1f);
            float targetPitch = forwardSpeedRatio * maxPitchTilt;

            float yawRatio = Mathf.Clamp(currentYawRate / yawSpeed, -1f, 1f);
            float targetRoll = -yawRatio * maxRollTilt;

            currentPitchAngle = Mathf.Lerp(currentPitchAngle, targetPitch, tiltSmoothing * Time.fixedDeltaTime);
            currentRollAngle = Mathf.Lerp(currentRollAngle, targetRoll, tiltSmoothing * Time.fixedDeltaTime);

            if (visualModel == null)
            {
                // Apply pitch & roll directly to the drone body when no separate child visualModel is used
                rb.MoveRotation(Quaternion.Euler(currentPitchAngle, currentYawAngle, currentRollAngle));
            }
            else if (Mathf.Abs(currentYawRate) > 0.01f)
            {
                rb.MoveRotation(flatYaw);
            }
        }

        private void HandleMovementFixed()
        {
            Vector3 flatForward = Quaternion.Euler(0f, currentYawAngle, 0f) * Vector3.forward;
            Vector3 targetVelocity = (flatForward * (forwardInput * moveSpeed))
                                   + (Vector3.up * (verticalInput * verticalSpeed));

            if (transform.position.y >= maxAltitude && targetVelocity.y > 0f)
            {
                targetVelocity.y = 0f;
            }
            else if (transform.position.y <= minAltitude && targetVelocity.y < 0f)
            {
                targetVelocity.y = 0f;
            }

            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, movementSmoothing * Time.fixedDeltaTime);
            rb.linearVelocity = currentVelocity;
        }

        private void HandleFiring()
        {
            if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextFireTime)
            {
                FireMissile();
                nextFireTime = Time.time + fireCooldown;
            }
        }

        private void FireMissile()
        {
            if (missilePrefab == null || firePoint == null)
            {
                Debug.LogWarning("[DroneController] Missile Prefab or Fire Point is not assigned.");
                return;
            }

            Quaternion spawnRotation = GetCrosshairAimRotation();
            Instantiate(missilePrefab, firePoint.position, spawnRotation);

            if (sfxAudioSource != null && missileFireClip != null)
            {
                sfxAudioSource.PlayOneShot(missileFireClip);
            }
        }

        private Quaternion GetCrosshairAimRotation()
        {
            Camera cam = Camera.main;
            if (cam == null) return firePoint.rotation;

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 targetPoint = ray.GetPoint(150f);
            float closestDist = float.MaxValue;

            RaycastHit[] hits = Physics.RaycastAll(ray, 200f);
            foreach (RaycastHit hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    continue;
                }

                if (hit.distance < closestDist)
                {
                    closestDist = hit.distance;
                    targetPoint = hit.point;
                }
            }

            Vector3 aimDirection = (targetPoint - firePoint.position).normalized;
            return aimDirection.sqrMagnitude > 0.001f ? Quaternion.LookRotation(aimDirection) : firePoint.rotation;
        }

        private void UpdateVisualFeel()
        {
            if (visualModel == null) return;

            Quaternion targetRot = Quaternion.Euler(currentPitchAngle, 0f, currentRollAngle);
            visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, targetRot, tiltSmoothing * Time.deltaTime);

            // Subtle hover bobbing
            float bobOffset = Mathf.Sin(Time.time * hoverBobFrequency) * hoverBobAmplitude;
            visualModel.localPosition = visualInitialLocalPos + new Vector3(0f, bobOffset, 0f);
        }

        private void UpdateRotors()
        {
            if (rotors == null || rotors.Length == 0) return;

            bool isAscendingOrMoving = verticalInput > 0.1f || currentVelocity.sqrMagnitude > 0.5f;
            float spinSpeed = isAscendingOrMoving ? boostRotorSpeed : idleRotorSpeed;

            Vector3 worldSpinAxis = transform.TransformDirection(rotorSpinAxis.normalized);
            foreach (Transform rotor in rotors)
            {
                if (rotor != null)
                {
                    rotor.Rotate(worldSpinAxis, spinSpeed * Time.deltaTime, Space.World);
                }
            }
        }

        private void UpdateAudioAndVFX()
        {
            bool isMoving = currentVelocity.sqrMagnitude > 0.25f;

            if (engineAudioSource != null)
            {
                float targetPitch = isMoving ? 1.2f : 0.95f;
                engineAudioSource.pitch = Mathf.Lerp(engineAudioSource.pitch, targetPitch, 5f * Time.deltaTime);
            }

            if (thrusterParticles != null)
            {
                foreach (ParticleSystem ps in thrusterParticles)
                {
                    if (ps == null) continue;
                    if (!ps.isPlaying) ps.Play();
                }
            }
        }
    }
}
