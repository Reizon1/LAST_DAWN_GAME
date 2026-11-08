using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>Compilación del ejecutable de Windows (menú Last Dawn/Build/Windows).</summary>
    public static class BuildTools
    {
        public const string OutputPath = "Builds/Windows/LastDawn.exe";

        [MenuItem("Last Dawn/Build/Windows (x64)")]
        public static string BuildWindows()
        {
            PlayerSettings.productName = "Last Dawn";
            PlayerSettings.companyName = "Last Dawn Team";
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.visibleInBackground = true;

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            var s = report.summary;
            var msg = $"BUILD {s.result}: {s.totalErrors} errores, {s.totalWarnings} avisos, {s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:F0} s → {OutputPath}";
            Debug.Log(msg);
            return msg;
        }
    }
}
