using System.Collections.Generic;
using UnityEngine;
using HordeProtocol.Data;
using VContainer;
using VContainer.Unity;

namespace HordeProtocol.Gameplay
{
    public class EnemyFactory
    {
        private readonly Dictionary<GameObject, EnemyObjectPooling> enemyPooling = new();


        private IObjectResolver resolver;
        [Inject] public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public GameObject CreateEnemy(SO_Enemy enemyData)
        {
            GameObject prefab = enemyData.enemyGameObject;

            if(!enemyPooling.TryGetValue(prefab, out EnemyObjectPooling pool))
            {
                pool = new EnemyObjectPooling(resolver, prefab, 5);
                enemyPooling.Add(prefab, pool);
            }

            return pool.GetEnemy();
        }
    }
}
