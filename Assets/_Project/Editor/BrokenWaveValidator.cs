using UnityEditor;
using HordeProtocol.Data;
using UnityEngine;

namespace HordeProtocol.Editor
{
    public class BrokenWaveValidator : EditorWindow
    {
        [MenuItem("Horde/Validate Waves")]
        public static void OpenWindow()
        {
            GetWindow<BrokenWaveValidator>("Broken Wave Validator");
        }

        private void OnGUI()
        {
            if (GUILayout.Button("Validate Broken Waves"))
            {
                ValidateBrokenWaves();
            }
        }

        public static void ValidateBrokenWaves()
        {
            string[] wavePaths = AssetDatabase.FindAssets("t:SO_Wave");

            foreach (string wavePath in wavePaths)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(wavePath);
                SO_Wave wave = AssetDatabase.LoadAssetAtPath<SO_Wave>(assetPath);
                if (wave != null)
                {
                    for (int i = 0; i < wave.Enemies.Count; i++)
                    {
                        if (wave.Enemies == null)
                        {
                            EditorGUIUtility.PingObject(wave);
                            EditorUtility.DisplayDialog("Broken Wave Validator", $"Wave '{wave.name}' has a null Enemies list. Please fix it.", "OK");
                        }
                        else if (wave.Enemies[i] == null)
                        {
                            EditorGUIUtility.PingObject(wave);
                            EditorUtility.DisplayDialog("Broken Wave Validator", $"Wave '{wave.name}' has a null enemy at index {i}. Please fix it.", "OK");
                        }
                        else if (wave.Enemies[i].enemyGameObject == null)
                        {
                            EditorGUIUtility.PingObject(wave);
                            EditorUtility.DisplayDialog("Broken Wave Validator", $"Wave '{wave.name}' has an enemy with a null EnemyObject at index {i}. Please fix it.", "OK");
                        }
                    }
                }
            }
        }
    }
}
