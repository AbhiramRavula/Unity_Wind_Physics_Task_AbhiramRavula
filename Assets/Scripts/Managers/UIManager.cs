using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DroneCombat
{
    /// <summary>
    /// Manages the Play Menu, HUD (crosshair, health bar, enemy/target counters),
    /// respawn banner, Win screen, and Restart button.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject playMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject respawnBanner;

        [Header("HUD Elements")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text enemiesCountText;
        [SerializeField] private TMP_Text targetsCountText;

        public void ShowPlayMenu()
        {
            if (playMenuPanel != null) playMenuPanel.SetActive(true);
            if (hudPanel != null) hudPanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (respawnBanner != null) respawnBanner.SetActive(false);
        }

        public void ShowHUD()
        {
            if (playMenuPanel != null) playMenuPanel.SetActive(false);
            if (hudPanel != null) hudPanel.SetActive(true);
            if (winPanel != null) winPanel.SetActive(false);
            if (respawnBanner != null) respawnBanner.SetActive(false);
        }

        public void ShowWinScreen()
        {
            if (playMenuPanel != null) playMenuPanel.SetActive(false);
            if (hudPanel != null) hudPanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(true);
            if (respawnBanner != null) respawnBanner.SetActive(false);
        }

        public void ShowRespawnNotice(bool show)
        {
            if (respawnBanner != null) respawnBanner.SetActive(show);
        }

        public void UpdateHealthBar(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }

            if (healthText != null)
            {
                healthText.text = $"HP: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
            }
        }

        public void UpdateCounters(int enemiesRemaining, int targetsRemaining)
        {
            if (enemiesCountText != null)
            {
                enemiesCountText.text = $"Enemies: {enemiesRemaining}";
            }

            if (targetsCountText != null)
            {
                targetsCountText.text = $"Targets: {targetsRemaining}";
            }
        }

        public void OnPlayButtonClicked()
        {
            GameManager.Instance?.StartGame();
        }

        public void OnRestartButtonClicked()
        {
            GameManager.Instance?.RestartGame();
        }
    }
}
