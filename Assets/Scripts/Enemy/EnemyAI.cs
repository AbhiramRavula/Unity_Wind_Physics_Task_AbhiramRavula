using UnityEngine;
using UnityEngine.AI;

namespace DroneCombat
{
    /// <summary>
    /// Patrols waypoints via NavMeshAgent. Stops and shoots at the player drone
    /// when it enters detection range with line of sight.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Patrol Settings")]
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float waypointTolerance = 1.2f;
        [SerializeField] private float waitAtWaypointTime = 1f;

        [Header("Detection & Combat")]
        [SerializeField] private float detectionRadius = 28f;
        [SerializeField] private float turnSpeed = 8f;
        [SerializeField] private float fireInterval = 1.2f;
        [SerializeField] private Transform firePoint;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private LayerMask lineOfSightMask = ~0;

        [Header("Audio & Animation (Optional)")]
        [SerializeField] private AudioSource sfxAudioSource;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private Animator animator;

        private NavMeshAgent agent;
        private Transform playerTransform;
        private DroneHealth playerHealth;
        private int currentWaypointIndex;
        private float waitTimer;
        private float nextFireTime;
        private bool isDestroyed;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
                playerHealth = playerObj.GetComponent<DroneHealth>();
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterEnemy(this);
            }

            if (waypoints != null && waypoints.Length > 0 && agent.isOnNavMesh)
            {
                agent.SetDestination(waypoints[0].position);
            }
        }

        private void Update()
        {
            if (isDestroyed) return;

            if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
            {
                if (agent.isOnNavMesh) agent.isStopped = true;
                UpdateAnimator(0f, false);
                return;
            }

            if (CanDetectPlayer())
            {
                EngagePlayer();
            }
            else
            {
                Patrol();
            }
        }

        private bool CanDetectPlayer()
        {
            if (playerTransform == null) return false;
            if (playerHealth != null && playerHealth.IsDead) return false;

            Vector3 origin = firePoint != null ? firePoint.position : transform.position + Vector3.up * 1.5f;
            Vector3 toPlayer = playerTransform.position - origin;
            float distance = toPlayer.magnitude;

            if (distance > detectionRadius) return false;

            if (Physics.Raycast(origin, toPlayer.normalized, out RaycastHit hit, detectionRadius, lineOfSightMask))
            {
                return hit.transform == playerTransform || hit.transform.IsChildOf(playerTransform);
            }

            return false;
        }

        private void EngagePlayer()
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
            }

            // Rotate horizontally toward the drone
            Vector3 flatDir = playerTransform.position - transform.position;
            flatDir.y = 0f;
            if (flatDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(flatDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }

            UpdateAnimator(0f, true);

            if (Time.time >= nextFireTime)
            {
                FireAtPlayer();
                nextFireTime = Time.time + fireInterval;
            }
        }

        private void FireAtPlayer()
        {
            if (projectilePrefab == null || firePoint == null || playerTransform == null) return;

            Vector3 aimDir = (playerTransform.position - firePoint.position).normalized;
            Quaternion aimRot = Quaternion.LookRotation(aimDir);

            Instantiate(projectilePrefab, firePoint.position, aimRot);

            if (muzzleFlash != null)
            {
                muzzleFlash.Play();
            }

            if (sfxAudioSource != null && shootClip != null)
            {
                sfxAudioSource.PlayOneShot(shootClip);
            }
        }

        private void Patrol()
        {
            if (waypoints == null || waypoints.Length == 0 || !agent.isOnNavMesh)
            {
                UpdateAnimator(0f, false);
                return;
            }

            agent.isStopped = false;
            UpdateAnimator(agent.velocity.magnitude, false);

            if (!agent.pathPending && agent.remainingDistance <= waypointTolerance)
            {
                waitTimer += Time.deltaTime;
                if (waitTimer >= waitAtWaypointTime)
                {
                    currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                    agent.SetDestination(waypoints[currentWaypointIndex].position);
                    waitTimer = 0f;
                }
            }
        }

        private void UpdateAnimator(float speed, bool isShooting)
        {
            if (animator == null) return;
            animator.SetFloat("Speed", speed);
            animator.SetBool("IsShooting", isShooting);
        }

        public void DestroyEnemy()
        {
            if (isDestroyed) return;
            isDestroyed = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.UnregisterEnemy(this);
            }

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}
