using System;
using System.IO;

public static class ProjectSmokeTests
{
    [CoreTest("project version is pinned")]
    public static void ProjectVersionIsPinned()
    {
        string projectVersionPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "RiftRunner",
            "ProjectSettings",
            "ProjectVersion.txt");

        string projectVersion = File.ReadAllText(projectVersionPath);
        AssertEx.True(
            projectVersion.Contains("2021.3.3f1"),
            "Expected ProjectVersion.txt to contain 2021.3.3f1.");
    }
}
