using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RiftRunner.Editor
{
public static class BuildAutomation
{
    [MenuItem("Rift Runner/Generate And Build Mac Development")]
    public static void BuildMacDevelopment()
    {
        GenerateCampaign();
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

    public static void GenerateVerticalSlice()
    {
        VerticalSliceBuilder.Build();
    }

    public static void GenerateCampaign()
    {
        CampaignSceneBuilder.BuildAll();
    }
}
}
