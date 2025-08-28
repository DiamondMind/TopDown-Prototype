using UnityEngine;
using DiamondMind.TopDownPrototype.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

namespace DiamondMind.TopDownPrototype.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [SerializeField] private EnemySpawner _enemySpawner;

        [Header("---------- Events ----------")]
        public UnityEvent onGameOver;

        public bool GameStopped { get; private set; }
        
        private int score;
        private float survivalTimer;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(this.gameObject);
                
                return;
            }

            // Reset timescale after restarting game
            Time.timeScale = 1f;
        }

        private void Start()
        {
            if(_enemySpawner == null) _enemySpawner = FindAnyObjectByType<EnemySpawner>();
        }

        private void Update()
        {
            // Add points for survival time
            survivalTimer += Time.deltaTime;
            if (survivalTimer >= 1f)
            {
                AddScore(1); // +1 every second survived
                survivalTimer = 0f;
            }
        }

        public void AddScore(int amount)
        {
            score += amount;
        }

        public int GetScore() => score;

        public int GetActiveEnemies()
        {
            if(_enemySpawner)
            {
                return _enemySpawner.enemiesCount;
            }

            return -1;
        }

        public int GetDifficulty()
        {
            if (_enemySpawner)
            {
                return _enemySpawner.difficultyLevel;
            }

            return -1;
        }

        public void StopGame()
        {
            Time.timeScale = 0f;
            GameStopped = true; 
            onGameOver.Invoke();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void RestartGame()
        {
            // Reload thecurrent scene
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }

    }
}

