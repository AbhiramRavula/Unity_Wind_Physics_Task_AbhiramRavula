using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Projectile fired by EnemyAI at the player drone.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 35f;
        [SerializeField] private float damage = 15f;
        [SerializeField] private float lifeTime = 4f;
        [SerializeField] private GameObject hitEffectPrefab;

        private Rigidbody rb;
        private bool hasHit;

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
            if (hasHit) return;
            if (collision.gameObject.CompareTag("Enemy")) return;

            hasHit = true;

            if (collision.gameObject.CompareTag("Player"))
            {
                DroneHealth droneHealth = collision.gameObject.GetComponentInParent<DroneHealth>();
                if (droneHealth != null)
                {
                    droneHealth.TakeDamage(damage);
                }
            }

            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
