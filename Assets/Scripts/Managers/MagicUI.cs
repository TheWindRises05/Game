using UnityEngine;
using UnityEngine.UI;

public class MagicUI : MonoBehaviour
{
    [SerializeField] private GameObject bg1Object;
    [SerializeField] private GameObject bg2Object;
    [SerializeField] private Button telescopeButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button[] extraButtons;

    public static MagicUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ShowBg1();

        ItemManager.OnTelescopeObtained += OnTelescopeObtained;
        UpdateTelescopeButton();
        UpdateExtraButtons();

        if (extraButtons != null)
        {
            foreach (var btn in extraButtons)
            {
                if (btn != null)
                    btn.onClick.AddListener(() => OnExtraButtonClick(btn));
            }
        }
    }

    private void OnDestroy()
    {
        ItemManager.OnTelescopeObtained -= OnTelescopeObtained;
    }

    private void UpdateTelescopeButton()
    {
        bool hasTelescope = ItemManager.Instance != null && ItemManager.Instance.HasTelescope;
        if (telescopeButton != null)
            telescopeButton.gameObject.SetActive(hasTelescope);
    }

    private void UpdateExtraButtons()
    {
        if (extraButtons != null)
        {
            foreach (var btn in extraButtons)
            {
                if (btn != null)
                    btn.gameObject.SetActive(false);
            }
        }
    }

    private void OnTelescopeObtained(bool hasTelescope)
    {
        if (telescopeButton != null)
            telescopeButton.gameObject.SetActive(hasTelescope);
    }

    private void OnExtraButtonClick(Button btn)
    {
        if (btn != null)
            btn.gameObject.SetActive(false);
    }

    public void ShowBg1()
    {
        if (bg1Object != null) bg1Object.SetActive(true);
        if (bg2Object != null) bg2Object.SetActive(false);
    }

    public void ShowBg2()
    {
        if (bg1Object != null) bg1Object.SetActive(false);
        if (bg2Object != null) bg2Object.SetActive(true);
    }

    public void ShowExtraButtons()
    {
        if (extraButtons != null)
        {
            foreach (var btn in extraButtons)
            {
                if (btn != null)
                    btn.gameObject.SetActive(true);
            }
        }
    }
}
