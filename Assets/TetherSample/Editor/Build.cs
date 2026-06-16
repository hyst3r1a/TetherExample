// TetherSample – Build entry points for batchmode (-executeMethod TetherSample.Build.BuildAndroid)
// Used by T-P0-018 (E2E stamping test) and T-P1-018 (hardware matrix).

using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TetherSample
{
    public static class Build
    {
        private const string OutputDir = "Output/Android";

        /// <summary>
        /// Builds an Android APK in the Output/Android folder.
        /// The Tether IPostprocessBuildWithReport hook fires automatically after the build.
        /// Invoked via: Unity -executeMethod TetherSample.Build.BuildAndroid
        /// </summary>
        public static void BuildAndroid()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = $"{OutputDir}/TetherSampleMinimal.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            System.IO.Directory.CreateDirectory(OutputDir);
            var report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[TetherSample] Build failed: {report.summary.result}");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"[TetherSample] Build succeeded: {report.summary.outputPath}");
            EditorApplication.Exit(0);
        }
    }
}
