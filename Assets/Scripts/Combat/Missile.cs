using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Rigidbody-driven player missile. Explodes on collision and destroys Enemies or Targets.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Missile : MonoBehaviour
    {
        [Header("Missile Settings")]
        [SerializeField] private float speed = 45f;
        [SerializeField] private float lifeTime = 5f;
        [SerializeField] private float explosionSoundVolume = 0.85f;

        [Header("Effects")]
        [SerializeField] private GameObject explosionPrefab;
        [SerializeField] private AudioClip explosionClip;

        private Rigidbody rb;
        private bool hasExploded;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
        }

        private void Start()
        {
            rb.linearVelocity = transform.forward * speed;
            Destroy(gameObject, lifeTime);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasExploded) return;

            // Ignore hitting the player drone itself
            if (collision.gameObject.CompareTag("Player")) return;

            hasExploded = true;
            HandleHit(collision.gameObject);
            Explode();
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
