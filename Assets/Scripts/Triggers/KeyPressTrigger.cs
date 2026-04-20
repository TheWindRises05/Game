using UnityEngine;

public class KeyPressTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string subtitleText;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private bool isPlayerNear = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            isPlayerNear = false;
        }
    }

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(interactKey))
        {
            if (SubtitleManager.Instance != null && !string.IsNullOrEmpty(subtitleText))
            {
                SubtitleManager.Instance.ShowSubtitle(subtitleText);
            }
        }
    }
}