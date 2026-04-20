using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractableObject : MonoBehaviour
{
    [Header("设置")]
    [SerializeField] private GameObject targetUI;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private Button exitButton;

    [Header("交互设置")]
    [SerializeField] private string interactMessage = "按 E 交互";
    [SerializeField] private Text interactionText;

    private bool isPlayerNear = false;
    private bool isUIOpen = false;

    protected virtual void Start()
    {
        if (targetUI != null)
            targetUI.SetActive(false);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitButtonClick);
    }

    protected virtual void Update()
    {
        if (!isPlayerNear && isUIOpen)
        {
            CloseUI();
        }

        if (Input.GetKeyDown(KeyCode.E) && isPlayerNear && !isUIOpen)
        {
            OpenUI();
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            isPlayerNear = true;
            ShowInteractionText();
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            isPlayerNear = false;
            HideInteractionText();
            CloseUI();
        }
    }

    protected virtual void OpenUI()
    {
        if (targetUI != null)
        {
            targetUI.SetActive(true);
            isUIOpen = true;
        }
    }

    public virtual void CloseUI()
    {
        if (targetUI != null)
        {
            targetUI.SetActive(false);
            isUIOpen = false;
        }
    }

    protected virtual void ShowInteractionText()
    {
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(true);
            interactionText.text = interactMessage;
        }
    }

    protected virtual void HideInteractionText()
    {
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(false);
        }
    }

    public virtual void OnExitButtonClick()
    {
        Debug.Log("Exit button clicked!");
        CloseUI();
    }

    public void OnItemButtonClick(Button button)
    {
        Transform item = button.transform;

        TableItemData componentData = item.GetComponent<TableItemData>();
        Sprite icon = null;
        string itemName = item.name;
        string type = "Default";

        if (componentData != null)
        {
            icon = componentData.GetIcon();
            itemName = componentData.GetItemName();
            type = componentData.GetItemType();
            Debug.Log($"OnItemButtonClick: {itemName}, icon: {(icon != null ? icon.name : "NULL")}, type: {type}");
            ItemManager.Instance?.AddItem(itemName, icon, type);
            Destroy(item.gameObject);
        }
        else
        {
            Image img = item.GetComponent<Image>();
            icon = img != null ? img.sprite : null;
            Debug.Log($"OnItemButtonClick: {item.name}, icon: {(icon != null ? icon.name : "NULL")}");
            ItemManager.Instance?.AddItem(item.name, icon);
            Destroy(item.gameObject);
        }
    }
}