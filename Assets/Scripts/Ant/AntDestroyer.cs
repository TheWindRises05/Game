using UnityEngine;

public class AntDestroyer : MonoBehaviour
{
    [SerializeField] private Camera zoomCamera;
    [SerializeField] private GameObject target;
    [SerializeField] private GameObject bloodEffect;
    [SerializeField] private float destroyTime = 3f;

    private float timer = 0f;
    private bool isDestroyed = false;

    private void Start()
    {
        if (bloodEffect != null)
            bloodEffect.SetActive(false);
    }

    private void Update()
    {
        if (zoomCamera == null) return;

        if (zoomCamera.enabled && !isDestroyed)
        {
            timer += Time.deltaTime;
            if (timer >= destroyTime && target != null)
            {
                Destroy(target);
                isDestroyed = true;
                ShowBlood();
            }
        }
        else
        {
            timer = 0f;
        }
    }

    private void ShowBlood()
    {
        if (bloodEffect != null)
            bloodEffect.SetActive(true);

        MagicUI.Instance?.ShowBg2();
        MagicUI.Instance?.ShowExtraButtons();
    }
}