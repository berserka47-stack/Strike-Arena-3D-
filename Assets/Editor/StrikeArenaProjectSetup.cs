#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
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
        PlayerSettings.Android.minSdkVersion = Android最低SdkVersion();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Strike Arena scene and Android settings prepared. Link Unity Gaming Services and resolve packages before testing online rooms.");
        EditorUtility.DisplayDialog("Strike Arena", "Project setup complete. Open the scene and press Play. For APK: Tools > Strike Arena > Build Android APK. Unity Android Build Support is required.", "OK");
    }

    [MenuItem("Tools/Strike Arena/Build Android APK")]
    public static void BuildAndroidApk()
    {
        if (!EditorUserBuildSettings.GetBuildSettingsSceneList().Contains(ScenePath))
        {
            EditorUtility.DisplayDialog("Strike Arena", "Run Prepare Project first so the startup scene is included.", "OK");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = ApkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Android APK created: " + Path.GetFullPath(ApkPath));
            EditorUtility.RevealInFinder(Path.GetFullPath(ApkPath));
            EditorUtility.DisplayDialog("Strike Arena", "APK created successfully at:\n" + Path.GetFullPath(ApkPath), "OK");
        }
        else
        {
            Debug.LogError("Android build failed: " + report.summary.result + " | " + report.summary.totalErrors + " errors.");
            EditorUtility.DisplayDialog("Strike Arena", "Build failed. Check the Unity Console and Build report.", "OK");
        }
    }

    private static AndroidSdkVersions Android最低SdkVersion()
    {
        return AndroidSdkVersions.AndroidApiLevel24;
    }
}
#endif
