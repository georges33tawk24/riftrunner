using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RiftRunner.Editor
{
public static class BuildAutomation
{
    private const string ApplicationIdentifier = "com.georges.riftrunner";

    [MenuItem("Rift Runner/Generate And Build Mac Development")]
    public static void BuildMacDevelopment()
    {
        PreparePublishingProject();
        string outputDirectory = Path.GetFullPath("Builds/MacDevelopment");
        Directory.CreateDirectory(outputDirectory);
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = CampaignSceneBuilder.GetBuildScenePaths(),
            locationPathName = Path.Combine(outputDirectory, "RiftRunner.app"),
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.Development
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Mac development build failed: " + report.summary.result);
        }

        Debug.Log("Mac development build created at " + options.locationPathName);
    }

    [MenuItem("Rift Runner/Build Android Development APK")]
    public static void BuildAndroidDevelopment()
    {
        PreparePublishingProject();
        string outputDirectory = Path.GetFullPath("Builds/AndroidDevelopment");
        Directory.CreateDirectory(outputDirectory);
        EditorUserBuildSettings.buildAppBundle = false;
        BuildPlayer(
            BuildTarget.Android,
            Path.Combine(outputDirectory, "RiftRunner.apk"),
            BuildOptions.Development);
    }

    [MenuItem("Rift Runner/Build Android Release AAB")]
    public static void BuildAndroidAppBundle()
    {
        PreparePublishingProject();
        string outputDirectory = Path.GetFullPath("Builds/AndroidRelease");
        Directory.CreateDirectory(outputDirectory);
        EditorUserBuildSettings.buildAppBundle = true;
        BuildPlayer(
            BuildTarget.Android,
            Path.Combine(outputDirectory, "RiftRunner.aab"),
            BuildOptions.None);
    }

    [MenuItem("Rift Runner/Export iOS Xcode Project")]
    public static void ExportIosXcodeProject()
    {
        PreparePublishingProject();
        string outputDirectory = Path.GetFullPath("Builds/iOS");
        Directory.CreateDirectory(outputDirectory);
        BuildPlayer(BuildTarget.iOS, outputDirectory, BuildOptions.None);
    }

    public static void PreparePublishingProject()
    {
        ConfigurePlayerSettings();
        GenerateCampaign();
    }

    public static void GenerateVerticalSlice()
    {
        VerticalSliceBuilder.Build();
    }

    public static void GenerateCampaign()
    {
        CampaignSceneBuilder.BuildAll();
    }

    private static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "Rift Runner Studio";
        PlayerSettings.productName = "Rift Runner: Lost Render";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, ApplicationIdentifier);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, ApplicationIdentifier);
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.iOS.targetOSVersionString = "13.0";
    }

    private static void BuildPlayer(BuildTarget target, string outputPath, BuildOptions options)
    {
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = CampaignSceneBuilder.GetBuildScenePaths(),
            locationPathName = outputPath,
            target = target,
            options = options
        });
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new InvalidOperationException(
                target + " build failed: " + report.summary.result);
        }

        Debug.Log(target + " build created at " + outputPath);
    }
}
}
