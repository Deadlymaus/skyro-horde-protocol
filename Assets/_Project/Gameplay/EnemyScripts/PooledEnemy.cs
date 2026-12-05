using UnityEngine;

namespace HordeProtocol.Gameplay
{
    public class PooledEnemy : MonoBehaviour
    {
        public EnemyObjectPooling Pool { get; set; }

        public void ReturnToPool()
        {
            if(Pool != null)
            {
                Pool.ReturnEnemy(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
