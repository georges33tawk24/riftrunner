using System;
using System.IO;

public static class ProjectSmokeTests
{
    [CoreTest("project version is pinned")]
    public static void ProjectVersionIsPinned()
    {
        string repositoryRoot = FindRepositoryRoot();
        string projectVersionPath = Path.Combine(
            repositoryRoot,
            "RiftRunner",
            "ProjectSettings",
            "ProjectVersion.txt");

        string projectVersion = File.ReadAllText(projectVersionPath);
        AssertEx.True(
            projectVersion.Contains("2021.3.3f1"),
            "Expected ProjectVersion.txt to contain 2021.3.3f1.");
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            string projectVersionPath = Path.Combine(
                directory.FullName,
                "RiftRunner",
                "ProjectSettings",
                "ProjectVersion.txt");

            if (File.Exists(projectVersionPath))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate the repository root.");
    }
}
