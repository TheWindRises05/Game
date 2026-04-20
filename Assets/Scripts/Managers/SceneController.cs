using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("填写要返回的场景名称")]
    public string targetSceneName = "StartScene";

    public void LoadPreviousScene()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}