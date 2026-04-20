using UnityEngine;

public class MouseClickTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string subtitleText;

    private void OnMouseDown()
    {
        if (SubtitleManager.Instance != null && !string.IsNullOrEmpty(subtitleText))
        {
            SubtitleManager.Instance.ShowSubtitle(subtitleText);
        }
    }
}