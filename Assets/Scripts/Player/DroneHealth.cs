using System;
using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Manages the player drone's health, damage feedback, destruction, and respawn state.
    /// </summary>
    public class DroneHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;

        [Header("Feedback")]
        [SerializeField] private GameObject explosionPrefab;
        [SerializeField] private AudioSource sfxAudioSource;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip destroyClip;
        [SerializeField] private GameObject visualRoot;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsDead { get; private set; }

        public event Action<float, float> OnHealthChanged;

        private DroneController droneController;
        private Collider[] colliders;

        private void Awake()
        {
            droneController = GetComponent<DroneController>();
            colliders = GetComponentsInChildren<Collider>();
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (sfxAudioSource != null && hitClip != null)
            {
                sfxAudioSource.PlayOneShot(hitClip);
            }

            if (CurrentHealth <= 0f)
            {
                Die();
            }
        }

        private void Die()
        {
            IsDead = true;

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            if (sfxAudioSource != null && destroyClip != null)
            {
                sfxAudioSource.PlayOneShot(destroyClip);
            }

            if (droneController != null)
            {
                droneController.SetControlsEnabled(false);
            }

            SetActiveVisualsAndColliders(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDroneDestroyed();
            }
        }

        public void Respawn(Vector3 position, Quaternion rotation)
        {
            IsDead = false;
            CurrentHealth = maxHealth;

            transform.SetPositionAndRotation(position, rotation);
            SetActiveVisualsAndColliders(true);

            if (droneController != null)
            {
                droneController.SetControlsEnabled(true);
            }

            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private void SetActiveVisualsAndColliders(bool active)
        {
            if (visualRoot != null)
            {
                visualRoot.SetActive(active);
            }

            if (colliders != null)
            {
                foreach (Collider col in colliders)
                {
                    if (col != null) col.enabled = active;
                }
            }
        }
    }
}
