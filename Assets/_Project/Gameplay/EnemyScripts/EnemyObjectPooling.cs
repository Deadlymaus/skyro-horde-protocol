using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace HordeProtocol.Gameplay
{
    public class EnemyObjectPooling
    {
        private readonly GameObject enemyPrefab;
        private readonly Queue<GameObject> EnemyPool = new Queue<GameObject>();
        private readonly IObjectResolver resolver;
        public EnemyObjectPooling(IObjectResolver resolver, GameObject prefab, int startSize)
        {
            this.resolver = resolver;
            enemyPrefab = prefab;

            for (int i = 0; i < startSize; i++)
            {
                EnemyPool.Enqueue(CreateNewEnemy());
            }
        }

        private GameObject CreateNewEnemy()
        {
            GameObject enemy = resolver.Instantiate(enemyPrefab);
            enemy.SetActive(false);

            if(!enemy.TryGetComponent(out PooledEnemy pooled))
            {
                pooled = enemy.AddComponent<PooledEnemy>();
            }
            pooled.Pool = this;
            return enemy;
        }

        public GameObject GetEnemy()
        {
            GameObject enemy = EnemyPool.Count > 0 ? EnemyPool.Dequeue() : CreateNewEnemy();
            enemy.SetActive(true);
            return enemy;
        }

        public void ReturnEnemy(GameObject enemy)
        {
            enemy.SetActive(false);
            EnemyPool.Enqueue(enemy);
        }
    }
}
