using System;
using System.IO;

public static class ProjectSmokeTests
{
    [CoreTest("core types use their subsystem namespaces")]
    public static void CoreTypesUseSubsystemNamespaces()
    {
        Type[] representativeTypes =
        {
            typeof(RiftRunner.Input.PlayerCommand),
            typeof(RiftRunner.Movement.DashTimer),
            typeof(RiftRunner.Combat.HealthModel),
            typeof(RiftRunner.Enemies.EnemyBrain),
            typeof(RiftRunner.Stage.StageProgressModel),
            typeof(RiftRunner.Progression.ProgressionService)
        };

        AssertEx.Equal(6, representativeTypes.Length, "Expected every Core subsystem namespace to compile.");
    }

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
