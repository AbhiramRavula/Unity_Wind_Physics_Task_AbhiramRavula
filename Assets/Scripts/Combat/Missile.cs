using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Rigidbody-driven player missile with swept SphereCast anti-tunneling detection.
    /// Explodes on collision and destroys Enemies or Targets.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Missile : MonoBehaviour
    {
        [Header("Missile Settings")]
        [SerializeField] private float speed = 45f;
        [SerializeField] private float lifeTime = 5f;
        [SerializeField] private float hitCheckRadius = 0.25f;
        [SerializeField] private float explosionSoundVolume = 0.85f;

        [Header("Effects")]
        [SerializeField] private GameObject explosionPrefab;
        [SerializeField] private AudioClip explosionClip;

        private Rigidbody rb;
        private Vector3 previousPosition;
        private bool hasExploded;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        private void Start()
        {
            previousPosition = transform.position;
            rb.linearVelocity = transform.forward * speed;
            Destroy(gameObject, lifeTime);
        }

        private void FixedUpdate()
        {
            if (hasExploded) return;

            // Swept SphereCast between last physics position and current position to prevent tunneling
            Vector3 delta = transform.position - previousPosition;
            float distance = delta.magnitude;

            if (distance > 0.001f)
            {
                RaycastHit[] hits = Physics.SphereCastAll(previousPosition, hitCheckRadius, delta.normalized, distance);
                foreach (RaycastHit hit in hits)
                {
                    if (IsSelfOrPlayerCollider(hit.collider)) continue;

                    hasExploded = true;
                    transform.position = hit.point;
                    HandleHit(hit.collider.gameObject);
                    Explode();
                    return;
                }
            }

            previousPosition = transform.position;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasExploded) return;
            if (IsSelfOrPlayerCollider(collision.collider)) return;

            hasExploded = true;
            HandleHit(collision.gameObject);
            Explode();
        }

        private bool IsSelfOrPlayerCollider(Collider col)
        {
            return col.transform == transform
                || col.transform.IsChildOf(transform)
                || col.CompareTag("Player")
                || col.GetComponentInParent<DroneController>() != null;
        }

        private void HandleHit(GameObject hitObject)
        {
            if (hitObject.CompareTag("Target"))
            {
                TargetObject target = hitObject.GetComponentInParent<TargetObject>();
                if (target != null)
                {
                    target.DestroyTarget();
                }
                else
                {
                    Destroy(hitObject);
                }
            }
            else if (hitObject.CompareTag("Enemy"))
            {
                EnemyAI enemy = hitObject.GetComponentInParent<EnemyAI>();
                if (enemy != null)
                {
                    enemy.DestroyEnemy();
                }
                else
                {
                    Destroy(hitObject);
                }
            }
        }

        private void Explode()
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            if (explosionClip != null)
            {
                AudioSource.PlayClipAtPoint(explosionClip, transform.position, explosionSoundVolume);
            }

            Destroy(gameObject);
        }
    }
}
