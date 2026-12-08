using FMODUnity;
using UnityEngine;

namespace HordeProtocol.Gameplay
{
    public class FMODManager : MonoBehaviour
    {
        public static void ChangeParameter(string parameterName, float value)
        {
            RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
        }
    }
}
