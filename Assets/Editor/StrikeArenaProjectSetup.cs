#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.Android;
using UnityEngine;
using UnityEngine.SceneManagement;
using StrikeArena.Bootstrap;

/// <summary>
/// Creates the starter scene and Android build configuration for Strike Arena 3D.
/// Run from Unity Editor: Tools > Strike Arena > Prepare Project.
/// </summary>
public static class StrikeArenaProjectSetup
{
    private const string ScenePath = "Assets/Scenes/StrikeArena.unity";
    private const string ApkPath = "Builds/Android/StrikeArena.apk";

    [MenuItem("Tools/Strike Arena/Prepare Project")]
    public static void PrepareProject()
    {
        PrepareProjectCore();
        if (!Application.isBatchMode)
            EditorUtility.DisplayDialog("Strike Arena", "Project setup complete. Open the scene and press Play. For APK: Tools > Strike Arena > Build Android APK. Unity Android Build Support is required.", "OK");
    }

    private static void PrepareProjectCore()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Builds/Android");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("StrikeArenaBootstrap");
        root.AddComponent<WarehouseSceneBootstrap>();
        EditorSceneManager.SaveScene(scene, ScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        PlayerSettings.productName = "Strike Arena 3D";
        PlayerSettings.companyName = "Bayniyazov";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.bayniyazov.strikearena3d");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Strike Arena scene and Android settings prepared.");
    }

    [MenuItem("Tools/Strike Arena/Build Android APK")]
    public static void BuildAndroidApk()
    {
        if (!System.Array.Exists(EditorBuildSettings.scenes, scene => scene.enabled && scene.path == ScenePath))
            PrepareProjectCore();

        BuildAndroidApkCore();
        if (!Application.isBatchMode)
        {
            EditorUtility.RevealInFinder(Path.GetFullPath(ApkPath));
            EditorUtility.DisplayDialog("Strike Arena", "APK created successfully at:\n" + Path.GetFullPath(ApkPath), "OK");
        }
    }

    // Entry point for a licensed Unity Editor running in GitHub Actions batch mode.
    public static void BuildAndroidApkForCI()
    {
        PrepareProjectCore();
        BuildAndroidApkCore();
    }

    private static void BuildAndroidApkCore()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new InvalidOperationException("Could not switch Unity to the Android build target. Install Android Build Support.");

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = ApkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("Android build failed: " + report.summary.result + " | " + report.summary.totalErrors + " errors.");

        Debug.Log("Android APK created: " + Path.GetFullPath(ApkPath));
    }
}
#endif
