#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Steam demo build helper. Menu: Reenkarnasyon > Build Windows Demo
// Batch: Unity.exe -batchmode -quit -projectPath <p> -executeMethod DemoBuild.BuildWindows
public static class DemoBuild
{
    const string OutDir = "Builds/Reenkarnasyon_Demo";

    [MenuItem("Reenkarnasyon/Build Windows Demo")]
    public static void BuildWindows()
    {
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Directory.CreateDirectory(OutDir);
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(OutDir, "Reenkarnasyon.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = System.Environment.GetCommandLineArgs().Contains("-devbuild") ? BuildOptions.Development : BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[DemoBuild] Result: {report.summary.result}, size {report.summary.totalSize / (1024 * 1024)} MB, errors {report.summary.totalErrors}");
        if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }

    // itch.io tarayıcı sürümü. Batch: -buildTarget WebGL -executeMethod DemoBuild.BuildWeb
    [MenuItem("Reenkarnasyon/Build Web (itch.io)")]
    public static void BuildWeb()
    {
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        const string webDir = "Builds/Reenkarnasyon_Web";
        if (Directory.Exists(webDir)) Directory.Delete(webDir, true);
        // itch.io sıkıştırma başlığı göndermiyor: sıkıştırmasız en güvenlisi
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = webDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[DemoBuild] Web result: {report.summary.result}, size {report.summary.totalSize / (1024 * 1024)} MB, errors {report.summary.totalErrors}");
        if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
#endif
