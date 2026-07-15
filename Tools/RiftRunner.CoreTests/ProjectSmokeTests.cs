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

    [CoreTest("Near rejects negative tolerances")]
    public static void NearRejectsNegativeTolerance()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => AssertEx.Near(1f, 1f, -0.01f, "Values should be near."),
            "Expected Near to reject a negative tolerance.");
    }

    [CoreTest("Near rejects finite compared with NaN")]
    public static void NearRejectsFiniteComparedWithNaN()
    {
        AssertEx.Throws<InvalidOperationException>(
            () => AssertEx.Near(1f, float.NaN, 0.01f, "Values should be near."),
            "Expected Near to reject a finite value compared with NaN.");
    }

    [CoreTest("Near rejects NaN compared with finite")]
    public static void NearRejectsNaNComparedWithFinite()
    {
        AssertEx.Throws<InvalidOperationException>(
            () => AssertEx.Near(float.NaN, 1f, 0.01f, "Values should be near."),
            "Expected Near to reject NaN compared with a finite value.");
    }

    [CoreTest("Near rejects NaN tolerances")]
    public static void NearRejectsNaNTolerance()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => AssertEx.Near(1f, 1f, float.NaN, "Values should be near."),
            "Expected Near to reject a NaN tolerance.");
    }

    [CoreTest("Throws rejects null callbacks")]
    public static void ThrowsRejectsNullCallback()
    {
        AssertEx.Throws<ArgumentNullException>(
            () => AssertEx.Throws<NullReferenceException>(null, "Expected an exception."),
            "Expected Throws to reject a null callback.");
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
