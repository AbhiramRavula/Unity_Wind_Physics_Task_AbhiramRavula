using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Marks a static dummy target (tagged "Target") and notifies GameManager when destroyed.
    /// </summary>
    public class TargetObject : MonoBehaviour
    {
        private bool isDestroyed;

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterTarget(this);
            }
        }

        public void DestroyTarget()
        {
            if (isDestroyed) return;
            isDestroyed = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.UnregisterTarget(this);
            }

            Destroy(gameObject);
        }
    }
}
