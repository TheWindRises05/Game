using UnityEngine;
using TMPro;

public class SubtitleTrigger : MonoBehaviour
{
    [Header("显示的字幕内容")]
    public string showText = "这里是靠近显示的字幕";

    [Header("触发距离 / 自动检测范围")]
    public float triggerDistance = 3f;

    [Header("目标玩家（填你的Player）")]
    public Transform player;

    // 全局唯一的字幕UI
    private TextMeshProUGUI subtitleText;

    void Start()
    {
        // 自动找到场景里的底部字幕
        subtitleText = FindObjectOfType<TextMeshProUGUI>();
        
        // 一开始隐藏
        if(subtitleText != null)
            subtitleText.enabled = false;

        // 如果没指定玩家，自动找Tag为Player的对象
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null || subtitleText == null) return;

        // 计算距离
        float distance = Vector3.Distance(transform.position, player.position);

        // 靠近显示 / 远离隐藏
        if (distance <= triggerDistance)
        {
            ShowSubtitle();
        }
        else
        {
            HideSubtitle();
        }
    }

    void ShowSubtitle()
    {
        subtitleText.text = showText;
        subtitleText.enabled = true;
    }

    void HideSubtitle()
    {
        subtitleText.enabled = false;
    }
}