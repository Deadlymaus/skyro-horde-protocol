using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;

namespace HordeProtocol.Editor
{
    public static class HordeBuild
    {
        private const string WindowsBuildPath = "Builds/Windows/HordeProtocol.exe";

        [MenuItem("Horde Protocol/Build Windows")]
        public static void BuildWindowsFromMenu()
        {
            Build(BuildTarget.StandaloneWindows64, WindowsBuildPath);
        }

        public static void BuildWindowsFromCommandLine()
        {
            Build(BuildTarget.StandaloneWindows64, WindowsBuildPath);
        }

        private static bool Build(BuildTarget target, string locationPathName)
        {
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions()
            {
                scenes = new[] { "Assets/Scenes/Arena.unity" },
                locationPathName = locationPathName,
                target = target
            };

            if(BuildResult.Succeeded == BuildPipeline.BuildPlayer(buildPlayerOptions).summary.result)
            {
                Debug.Log("Build succeeded!");
                return true;
            }

            Debug.LogError("Build failed!");
            return false;
        }
    }
}
