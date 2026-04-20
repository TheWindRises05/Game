using UnityEngine;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("菜单UI面板")]
    public GameObject pauseMenuPanel;

    [Header("关闭菜单的按钮")]
    public Button exitButton;

    [Header("打开菜单的按钮")]
    public Button openMenuButton;

    void Start()
    {
        // 初始化就显示菜单
        pauseMenuPanel.SetActive(true);
        // 一开始就暂停游戏
        Time.timeScale = 0f;
        // 按钮绑定事件
        exitButton.onClick.AddListener(CloseMenu);
        openMenuButton.onClick.AddListener(OpenMenu);
    }

    void Update()
    {
        // 按 ESC 关闭菜单
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMenu();
        }
    }

    // 打开菜单
    public void OpenMenu()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // 游戏暂停
    }

    // 关闭菜单
    public void CloseMenu()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; // 恢复游戏
    }
}