using System.Collections.Generic;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.Managers
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("---------- Spawner Settings ----------")]
        [SerializeField] private float spawnInterval = 3f;
        [Tooltip("Min enemies possible")]
        [SerializeField] private int minEnemies = 5;
        [Tooltip("Max enemies to start with")]
        [SerializeField] private int startMaxEnemies = 8;
        [Tooltip("Max enemies to possible")]
        [SerializeField] private int maxEnemiesCap = 30; 
        [SerializeField] private float difficultyRampInterval = 30f; 
        [SerializeField] private Vector3 spawnAreaSize = new Vector3(20, 0, 20);

        private List<GameObject> activeEnemies = new List<GameObject>();
        public int enemiesCount { get; private set; }
        public int difficultyLevel { get; private set; } = 1;
        private float difficultyTimer;
        private float timer;
        private int maxEnemies;

        private void Start()
        {
            maxEnemies = startMaxEnemies;

            while (activeEnemies.Count < minEnemies && activeEnemies.Count < maxEnemies)
            {
                SpawnEnemy();
            }
        }

        private void Update()
        {
            // Remove destroyed enemies from list
            activeEnemies.RemoveAll(enemy => enemy.activeSelf == false);
            enemiesCount = activeEnemies.Count;

            timer += Time.deltaTime;
            difficultyTimer += Time.deltaTime;

            // Spawn logic
            if (timer >= spawnInterval && activeEnemies.Count < maxEnemies)
            {
                do
                {
                    SpawnEnemy();
                } while (activeEnemies.Count < minEnemies && activeEnemies.Count < maxEnemies);

                timer = 0f;
            }

            // Difficulty scaling
            if (difficultyTimer >= difficultyRampInterval)
            {
                maxEnemies = Mathf.Min(maxEnemies + 1, maxEnemiesCap);
                difficultyLevel += 1;
                difficultyTimer = 0f;
            }
        }

        private void SpawnEnemy()
        {
            // Pick random position inside spawn area
            Vector3 randomOffset = new Vector3(Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f),  1f, Random.Range(-spawnAreaSize.z / 2f, spawnAreaSize.z / 2f));

            Vector3 spawnPosition = transform.position + randomOffset;

            // Pick a random enemy type to spawn
            GameObject newEnemy = null;
            float randomValue = Random.value;
            if (randomValue < 0.5f)
            {
                newEnemy = ObjectPoolManager.Instance.Get(StaticStrings.EnemyChaserPrefab);
            }
            else
            {
                newEnemy = ObjectPoolManager.Instance.Get(StaticStrings.EnemyShooterPrefab);
            }

            newEnemy.transform.position = spawnPosition;
            newEnemy.transform.rotation = Quaternion.identity;
            newEnemy.transform.SetParent(this.transform, true);

            activeEnemies.Add(newEnemy);
        }

        private void OnDrawGizmos()
        {
            // Visualize spawn area
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, spawnAreaSize);
        }
    }

}
