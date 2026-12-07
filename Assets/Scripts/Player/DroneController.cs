using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Controls player drone flight (W/S forward/back, A/D yaw, Q ascend, E descend)
    /// and missile firing (Spacebar), along with thruster VFX and engine audio.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class DroneController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 14f;
        [SerializeField] private float verticalSpeed = 9f;
        [SerializeField] private float yawSpeed = 100f;
        [SerializeField] private float movementSmoothing = 8f;
        [SerializeField] private float minAltitude = 1.2f;
        [SerializeField] private float maxAltitude = 35f;

        [Header("Visual Tilt (Optional)")]
        [SerializeField] private Transform visualModel;
        [SerializeField] private float maxPitchTilt = 12f;
        [SerializeField] private float tiltSmoothing = 6f;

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
        private float nextFireTime;
        private bool controlsEnabled = true;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.freezeRotation = true;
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

            HandleYaw();
            HandleFiring();
            UpdateVisualTilt();
            UpdateAudioAndVFX();
        }

        private void FixedUpdate()
        {
            if (!controlsEnabled || (GameManager.Instance != null && !GameManager.Instance.IsGameActive))
            {
                rb.linearVelocity = Vector3.zero;
                return;
            }

            HandleMovement();
        }

        public void SetControlsEnabled(bool enabled)
        {
            controlsEnabled = enabled;
            if (!enabled && rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                currentVelocity = Vector3.zero;
            }
        }

        private void HandleYaw()
        {
            float yawInput = 0f;
            if (Input.GetKey(KeyCode.A)) yawInput -= 1f;
            if (Input.GetKey(KeyCode.D)) yawInput += 1f;

            if (Mathf.Abs(yawInput) > 0.01f)
            {
                transform.Rotate(Vector3.up, yawInput * yawSpeed * Time.deltaTime, Space.World);
            }
        }

        private void HandleMovement()
        {
            float forwardInput = 0f;
            if (Input.GetKey(KeyCode.W)) forwardInput += 1f;
            if (Input.GetKey(KeyCode.S)) forwardInput -= 1f;

            float verticalInput = 0f;
            if (Input.GetKey(KeyCode.Q)) verticalInput += 1f; // Q = Ascend
            if (Input.GetKey(KeyCode.E)) verticalInput -= 1f; // E = Descend

            Vector3 targetVelocity = (transform.forward * (forwardInput * moveSpeed))
                                   + (Vector3.up * (verticalInput * verticalSpeed));

            // Clamp vertical velocity near altitude bounds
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

        private void UpdateVisualTilt()
        {
            if (visualModel == null) return;

            float forwardInput = 0f;
            if (Input.GetKey(KeyCode.W)) forwardInput += 1f;
            if (Input.GetKey(KeyCode.S)) forwardInput -= 1f;

            Quaternion targetRot = Quaternion.Euler(forwardInput * maxPitchTilt, 0f, 0f);
            visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, targetRot, tiltSmoothing * Time.deltaTime);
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
