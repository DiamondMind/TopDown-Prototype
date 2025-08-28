using System.Collections.Generic;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.Managers
{
    public class ObjectPoolManager : MonoBehaviour
    {
        public static ObjectPoolManager Instance { get; private set; }

        public bool debugMode;
        public List<Pool> pools;

        Dictionary<string, Queue<GameObject>> poolDictionary;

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

            poolDictionary = new Dictionary<string, Queue<GameObject>>();
            
            foreach (Pool pool in pools)
            {
                Queue<GameObject> objectPool = new Queue<GameObject>();

                for (int i = 0; i < pool.size; i++)
                {
                    GameObject obj = Instantiate(pool.prefab);
                    obj.name = pool.prefab.name;    // remove the (Clone) suffix added after instattiation to avoid errors
                    obj.SetActive(false);
                    obj.transform.SetParent(this.transform, true);
                    objectPool.Enqueue(obj);
                    if (pool.hideInHierachy) obj.hideFlags = HideFlags.HideInHierarchy;
                }

                poolDictionary.Add(pool.name, objectPool);
            }
        }

        /// <summary>
        /// Retrieves an object from the pool by its name. If the pool is empty, a new object is instantiated.
        /// </summary>
        /// <param name="name">The exact name of the object to retrieve from the pool.</param>
        /// <returns>The retrieved or newly instantiated GameObject.</returns>
        public GameObject Get(string name)
        {
            if (!poolDictionary.ContainsKey(name))
            {
                if (debugMode) Debug.LogWarning("Pool with name " + name + " doesn't exist.");
                return null;
            }

            GameObject obj;

            if (poolDictionary[name].Count > 0)
            {
                obj = poolDictionary[name].Dequeue();
            }
            else
            {
                // Instantiate a new object if the pool is empty
                Pool pool = pools.Find(p => p.name == name);
                obj = Instantiate(pool.prefab);
                obj.name = pool.prefab.name;
                if (debugMode) Debug.Log("Instantiated " + obj.name + " You might want to increase the pool size");
            }

            obj.hideFlags = HideFlags.None;
            obj.SetActive(true);

            return obj;
        }

        public void Return(string name, GameObject obj)
        {
            if (!poolDictionary.ContainsKey(name))
            {
                if (debugMode) Debug.LogWarning("Pool with name " + name + " doesn't exist.");
                Destroy(obj);
                return;
            }

            obj.SetActive(false);
            Pool pool = pools.Find(p => p.name == name);
            if (pool.hideInHierachy)
                obj.hideFlags = HideFlags.HideInHierarchy;
            obj.transform.SetParent(this.transform, true);
            poolDictionary[name].Enqueue(obj);
        }

        [System.Serializable]
        public struct Pool
        {
            [Tooltip("Must be thesame with the name of the prefab gameobject")]
            public string name;
            public GameObject prefab;
            public int size;
            public bool hideInHierachy;
        }
    }

}
