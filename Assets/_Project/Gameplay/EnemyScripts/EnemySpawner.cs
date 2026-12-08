using HordeProtocol.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using FMODUnity;
using Microsoft.CodeAnalysis.CSharp;

namespace HordeProtocol.Gameplay
{
    public class EnemySpawner : MonoBehaviour
    {
        public EventReference wave;

        public List<SO_Wave> waves;
        private int currentWaveIndex = 0;
        [SerializeField]
        private float timeToSpawn = 3f;

        [Inject] private EnemyFactory enemyFactory;

        public List<Transform> enemySpawns;

        private void Start()
        {
            StartCoroutine(RunWaves());

            RuntimeManager.PlayOneShot(wave);
            RuntimeManager.StudioSystem.setParameterByName("Wave", currentWaveIndex + 1);
        }

        IEnumerator RunWaves()
        {
            while(currentWaveIndex < waves.Count)
            {
                FMODManager.ChangeParameter("Wave", currentWaveIndex + 1);

                foreach(SO_Enemy enemy in waves[currentWaveIndex].Enemies)
                {
                    GameObject newEnemy = enemyFactory.CreateEnemy(enemy);

                    if(newEnemy != null)
                    {
                        newEnemy.transform.position =
                            enemySpawns[Random.Range(0, enemySpawns.Count)].position;
                    }

                    yield return new WaitForSeconds(timeToSpawn);
                }

                currentWaveIndex++;
            }

            Debug.Log("ALl waves completed");
        }
    }
}
