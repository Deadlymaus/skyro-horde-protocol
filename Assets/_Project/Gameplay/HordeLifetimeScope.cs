using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace HordeProtocol.Gameplay
{
    public class HordeLifetimeScope : LifetimeScope
    {
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private int poolStartSize = 10;
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<GameState>();
            builder.RegisterComponentInHierarchy<UI_References>();

            builder.Register<BulletObjectPooling>(Lifetime.Singleton).WithParameter(bulletPrefab).WithParameter(poolStartSize);
            builder.Register<EnemyObjectPooling>(Lifetime.Singleton).WithParameter(bulletPrefab).WithParameter(poolStartSize);
            builder.Register<EnemyFactory>(Lifetime.Singleton);
        }
    }
}
