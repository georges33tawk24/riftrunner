using System.Collections;
using NUnit.Framework;
using RiftRunner.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RiftRunner.Tests.PlayMode
{
public sealed class MenuFlowTests
{
    [UnityTest]
    public IEnumerator GeneratedMenuAndStageSelectHaveRuntimeControllers()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        yield return null;
        Assert.That(Object.FindObjectOfType<MainMenuController>(), Is.Not.Null);

        SceneManager.LoadScene("StageSelect", LoadSceneMode.Single);
        yield return null;
        Assert.That(Object.FindObjectOfType<StageSelectController>(), Is.Not.Null);
    }
}
}
