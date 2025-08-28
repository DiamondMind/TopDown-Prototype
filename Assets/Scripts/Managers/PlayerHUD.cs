using UnityEngine.UI;
using UnityEngine;
using DiamondMind.TopDownPrototype.Managers;
using DiamondMind.TopDownPrototype.Player;
using UnityEngine.Events;

namespace DiamondMind.TopDownPrototype.UI
{
    public class PlayerHUD : MonoBehaviour
    {
        [Header("---------- References ----------")]
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private Button reloadSceneButton;
        [SerializeField] private GameObject gameOverPanel;

        [Header("---------- Player UI ----------")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Slider dashCooldownSlider;

        [Header("---------- Game Stats UI ----------")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text enemiesText;
        [SerializeField] private Text difficultyText;

        private UnityAction restartAction;

        private void Start()
        {
            if(_playerHealth == null) _playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (_playerController == null) _playerController = FindFirstObjectByType<PlayerController>();

            if (_playerHealth != null)
            {
                healthSlider.maxValue = _playerHealth.MaxHealth;
                healthSlider.value = _playerHealth.CurrentHealth;
            }

            if (_playerController != null)
            {
                dashCooldownSlider.maxValue = _playerController.DashCooldown;
                dashCooldownSlider.value = _playerController.DashCooldown - _playerController.DashCooldownTimer;
            }

            if (GameManager.Instance != null)
            {
                restartAction = GameManager.Instance.RestartGame;
                GameManager.Instance.onGameOver.AddListener(DisplayGameOverPanel);
            }

            if (reloadSceneButton != null && restartAction != null)
                reloadSceneButton.onClick.AddListener(restartAction);
        }

        private void OnDisable()
        {
            if (reloadSceneButton != null && restartAction != null)
                reloadSceneButton.onClick.RemoveListener(restartAction);

            if (GameManager.Instance != null)
                GameManager.Instance.onGameOver.RemoveListener(DisplayGameOverPanel);
        }

        private void Update()
        {
            UpdateHealth();
            UpdateDashCooldown();
            UpdateScore();
            UpdateEnemies();
            UpdateDifficultyLevel();
        }

        private void UpdateHealth()
        {
            if (_playerHealth != null)
            {
                healthSlider.value = _playerHealth.CurrentHealth;
            }
        }

        private void UpdateDashCooldown()
        {
            if (_playerController != null)
            {
                dashCooldownSlider.value = _playerController.DashCooldown - _playerController.DashCooldownTimer;
            }
        }

        private void UpdateScore()
        {
            if (scoreText != null)
                scoreText.text = GameManager.Instance.GetScore().ToString();
        }

        private void UpdateEnemies()
        {
            enemiesText.text = GameManager.Instance.GetActiveEnemies().ToString();
        }

        private void UpdateDifficultyLevel()
        {
            difficultyText.text = GameManager.Instance.GetDifficulty().ToString();
        }

        private void DisplayGameOverPanel()
        {
            gameOverPanel.SetActive(true);
        }
    }
}

