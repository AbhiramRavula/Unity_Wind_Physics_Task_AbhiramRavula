using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DroneCombat
{
    /// <summary>
    /// Coordinates game state (Play menu, active combat, drone respawn, win/game over, restart)
    /// and tracks remaining Enemies and Targets.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Player & Respawn")]
        [SerializeField] private DroneHealth playerDrone;
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private float respawnDelay = 2f;

        [Header("UI Reference")]
        [SerializeField] private UIManager uiManager;

        public bool IsGameActive { get; private set; }

        private readonly List<EnemyAI> activeEnemies = new List<EnemyAI>();
        private readonly List<TargetObject> activeTargets = new List<TargetObject>();
        private bool gameEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            IsGameActive = false;
            gameEnded = false;

            if (playerDrone != null)
            {
                playerDrone.OnHealthChanged += HandleDroneHealthChanged;
            }

            if (uiManager != null)
            {
                uiManager.ShowPlayMenu();
                uiManager.UpdateCounters(activeEnemies.Count, activeTargets.Count);

                if (playerDrone != null)
                {
                    uiManager.UpdateHealthBar(playerDrone.CurrentHealth, playerDrone.MaxHealth);
                }
            }
        }

        private void OnDestroy()
        {
            if (playerDrone != null)
            {
                playerDrone.OnHealthChanged -= HandleDroneHealthChanged;
            }
        }

        public void StartGame()
        {
            IsGameActive = true;
            gameEnded = false;

            if (uiManager != null)
            {
                uiManager.ShowHUD();
                uiManager.UpdateCounters(activeEnemies.Count, activeTargets.Count);
            }
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void RegisterEnemy(EnemyAI enemy)
        {
            if (!activeEnemies.Contains(enemy))
            {
                activeEnemies.Add(enemy);
                uiManager?.UpdateCounters(activeEnemies.Count, activeTargets.Count);
            }
        }

        public void UnregisterEnemy(EnemyAI enemy)
        {
            if (activeEnemies.Remove(enemy))
            {
                uiManager?.UpdateCounters(activeEnemies.Count, activeTargets.Count);
                CheckWinCondition();
            }
        }

        public void RegisterTarget(TargetObject target)
        {
            if (!activeTargets.Contains(target))
            {
                activeTargets.Add(target);
                uiManager?.UpdateCounters(activeEnemies.Count, activeTargets.Count);
            }
        }

        public void UnregisterTarget(TargetObject target)
        {
            if (activeTargets.Remove(target))
            {
                uiManager?.UpdateCounters(activeEnemies.Count, activeTargets.Count);
                CheckWinCondition();
            }
        }

        public void OnDroneDestroyed()
        {
            if (gameEnded) return;

            IsGameActive = false;
            uiManager?.ShowRespawnNotice(true);
            Invoke(nameof(RespawnDrone), respawnDelay);
        }

        private void RespawnDrone()
        {
            if (gameEnded || playerDrone == null) return;

            Vector3 spawnPos = playerSpawnPoint != null ? playerSpawnPoint.position : new Vector3(0f, 5f, 0f);
            Quaternion spawnRot = playerSpawnPoint != null ? playerSpawnPoint.rotation : Quaternion.identity;

            playerDrone.Respawn(spawnPos, spawnRot);
            uiManager?.ShowRespawnNotice(false);
            IsGameActive = true;
        }

        private void HandleDroneHealthChanged(float current, float max)
        {
            uiManager?.UpdateHealthBar(current, max);
        }

        private void CheckWinCondition()
        {
            if (gameEnded) return;

            if (activeEnemies.Count == 0 && activeTargets.Count == 0)
            {
                gameEnded = true;
                IsGameActive = false;
                uiManager?.ShowWinScreen();
            }
        }
    }
}
