using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostGodGo.Editor
{
    public static class BureauBuild
    {
        private const string BureauScenePath = "Assets/Scenes/BureauDesk.unity";

        [MenuItem("Ghost God Go/Open Bureau Desk Scene")]
        public static void OpenBureauScene()
        {
            if (!File.Exists(BureauScenePath))
                throw new FileNotFoundException("Bureau Desk scene not found at " + BureauScenePath);
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(BureauScenePath, OpenSceneMode.Single);
        }

        [MenuItem("Ghost God Go/Export Bureau Desk (WebGL)")]
        public static void ExportWebBureau()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new BuildFailedException("Install Web Build Support for this Unity Editor.");
            if (!File.Exists(BureauScenePath))
                throw new BuildFailedException("Bureau Desk scene not found at " + BureauScenePath);

            string project = Directory.GetParent(Application.dataPath).FullName;
            string output = Path.Combine(project, "Build", "WebBureau");

            PlayerSettings.companyName = "HIST 169";
            PlayerSettings.productName = "Ghost God Go";
            PlayerSettings.WebGL.template = "PROJECT:Bureau";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { BureauScenePath },
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Bureau Desk WebGL build ended with " + report.summary.result);

            string srcLicenses = Path.Combine(project, "Licenses");
            if (Directory.Exists(srcLicenses))
            {
                string notices = Path.Combine(output, "Licenses");
                Directory.CreateDirectory(notices);
                foreach (string license in Directory.GetFiles(srcLicenses, "*.txt"))
                    File.Copy(license, Path.Combine(notices, Path.GetFileName(license)), true);
            }

            Debug.Log("Bureau Desk WebGL exported to " + output);
        }
    }
}
