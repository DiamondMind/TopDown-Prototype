using System.Collections.Generic;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.Managers
{
    public class PowerUpSpawner : MonoBehaviour
    {
        [Header("---------- Spawner Settings ----------")]
        [SerializeField] private float spawnInterval = 8f;
        [Tooltip("Max powerups available at once")]
        [SerializeField] private int maxPowerUps = 3;               
        [SerializeField] private Vector3 spawnAreaSize = new Vector3(20, 0, 20); 

        private List<GameObject> activePowerUps = new List<GameObject>();
        private float spawnTimer;

        private void Update()
        {
            activePowerUps.RemoveAll(p => p.activeSelf == false);

            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval && activePowerUps.Count < maxPowerUps)
            {
                SpawnPowerUp();
                spawnTimer = 0f;
            }
        }
        
        private void SpawnPowerUp()
        {
            // Pick random powerup prefab
            int randomID = Random.Range(0, 3); // will give 0, 1, or 2
            
            GameObject powerUp = null;
            if(randomID == 0)
            {
                powerUp = ObjectPoolManager.Instance.Get(StaticStrings.ShieldPrefab);
            }
            else if(randomID == 1)
            {
                powerUp = ObjectPoolManager.Instance.Get(StaticStrings.SpeedBoostPrefab);
            }
            else if(randomID == 2)
            {
                powerUp = ObjectPoolManager.Instance.Get(StaticStrings.DoubleDashPrefab);
            }

            // Pick random position inside defined area
            Vector3 randomPos = new Vector3(Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f), 0f, Random.Range(-spawnAreaSize.z / 2f, spawnAreaSize.z / 2f));

            powerUp.transform.position = randomPos;
            powerUp.transform.rotation = Quaternion.identity;
            powerUp.transform.SetParent(transform, true);

            activePowerUps.Add(powerUp);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, spawnAreaSize);
        }
    }
}

