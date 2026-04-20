using UnityEngine;
using TMPro;
using System.Collections;

public class SubtitleManager : MonoBehaviour
{
    public static SubtitleManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject subtitlePanel;
    [SerializeField] private TextMeshProUGUI subtitleText;

    [Header("Animation Settings")]
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float displayDuration = 3f;

    private CanvasGroup canvasGroup;
    private Coroutine currentFadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (subtitlePanel != null)
        {
            canvasGroup = subtitlePanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = subtitlePanel.AddComponent<CanvasGroup>();
            }
            subtitlePanel.SetActive(false);
            canvasGroup.alpha = 0f;
        }
    }

    public void ShowSubtitle(string text)
    {
        if (subtitlePanel == null || subtitleText == null) return;

        subtitleText.text = text;

        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }

        subtitlePanel.SetActive(true);
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }

        Canvas.ForceUpdateCanvases();
        currentFadeCoroutine = StartCoroutine(FadeAndWait(true));
    }

    private IEnumerator FadeAndWait(bool show)
    {
        // Fade in
        float start = show ? 0f : 1f;
        float end = show ? 1f : 0f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, end, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = end;

        if (show)
        {
            // Wait for display duration
            yield return new WaitForSeconds(displayDuration);

            // Fade out
            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            canvasGroup.alpha = 0f;
            subtitlePanel.SetActive(false);
        }
        else
        {
            subtitlePanel.SetActive(false);
        }
    }
}