using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("要跳转到的场景名称")]
    public string gameSceneName = "BedRoom";

    public void OnStartGameButtonClicked()
    {
        SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
    }
}