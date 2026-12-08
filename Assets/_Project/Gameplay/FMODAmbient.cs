using FMODUnity;
using UnityEngine;

namespace HordeProtocol.Gameplay
{
    public class FMODAmbient : MonoBehaviour
    {
        public EventReference ambient;

        private void Start()
        {
            RuntimeManager.PlayOneShot(ambient);
        }
    }
}
