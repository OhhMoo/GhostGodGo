using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GhostGodGo.Editor
{
    public static class BookBuild
    {
        [MenuItem("Ghost God Go/Export Web casebook")]
        public static void ExportWeb()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new BuildFailedException("Install Web Build Support for this Unity Editor.");
            string project = Directory.GetParent(Application.dataPath).FullName;
            string output = Path.Combine(project, "Build", "Web");
            PlayerSettings.companyName = "HIST 169";
            PlayerSettings.productName = "Ghost God Go";
            PlayerSettings.WebGL.template = "PROJECT:Book";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            var options = new BuildPlayerOptions {
                scenes = new [] { "Assets/Scenes/Casebook.unity" },
                locationPathName = output, target = BuildTarget.WebGL, options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Web build ended with " + report.summary.result);
            string notices = Path.Combine(output, "Licenses");
            Directory.CreateDirectory(notices);
            foreach (string license in Directory.GetFiles(Path.Combine(project, "Licenses"), "*.txt"))
                File.Copy(license, Path.Combine(notices, Path.GetFileName(license)), true);
            Debug.Log("Web casebook exported to " + output);
        }
    }
}
