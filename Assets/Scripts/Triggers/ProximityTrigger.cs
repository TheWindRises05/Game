using UnityEngine;

public class ProximityTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string subtitleText;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            if (SubtitleManager.Instance != null && !string.IsNullOrEmpty(subtitleText))
            {
                SubtitleManager.Instance.ShowSubtitle(subtitleText);
            }
        }
    }
}