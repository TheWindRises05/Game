using UnityEngine;
using UnityEngine.UI;

public class TelescopeButton : MonoBehaviour
{
    [SerializeField] private Button telescopeButton;

    private void Start()
    {
        if (telescopeButton != null)
        {
            telescopeButton.onClick.AddListener(OnTelescopeButtonClick);
        }

        if (ItemManager.Instance != null && ItemManager.Instance.HasTelescope)
        {
            if (telescopeButton != null)
                telescopeButton.gameObject.SetActive(true);
        }

        ItemManager.OnTelescopeObtained += OnTelescopeObtained;
    }

    private void OnDestroy()
    {
        ItemManager.OnTelescopeObtained -= OnTelescopeObtained;
    }

    private void OnTelescopeObtained(bool hasTelescope)
    {
        if (telescopeButton != null)
        {
            telescopeButton.gameObject.SetActive(hasTelescope);
        }
    }

    private void OnTelescopeButtonClick()
    {
        ItemManager.Instance?.UseTelescope();
    }
}
