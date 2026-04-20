using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("设置")]
    [SerializeField] private float slideDistance = 150f;
    [SerializeField] private float slideSpeed = 10f;
    [SerializeField] private Button toggleButton;

    private RectTransform inventoryRect;
    private float targetX;
    private float initialX;
    private bool isExpanded = false;

    private void Start()
    {
        inventoryRect = GetComponent<RectTransform>();

        if (toggleButton != null)
            toggleButton.onClick.AddListener(ToggleInventory);

        initialX = inventoryRect.anchoredPosition.x;
        targetX = initialX;
    }

    private void Update()
    {
        float currentX = inventoryRect.anchoredPosition.x;
        float newX = Mathf.Lerp(currentX, targetX, Time.deltaTime * slideSpeed);
        inventoryRect.anchoredPosition = new Vector2(newX, inventoryRect.anchoredPosition.y);
    }

    public void ToggleInventory()
    {
        isExpanded = !isExpanded;
        targetX = isExpanded ? initialX - slideDistance : initialX;
    }
}