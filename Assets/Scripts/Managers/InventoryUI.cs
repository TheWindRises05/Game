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
    private bool isExpanded = false;

    private void Start()
    {
        inventoryRect = GetComponent<RectTransform>();

        if (toggleButton != null)
            toggleButton.onClick.AddListener(ToggleInventory);

        targetX = inventoryRect.anchoredPosition.x;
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
        targetX = isExpanded ? inventoryRect.anchoredPosition.x - slideDistance : inventoryRect.anchoredPosition.x + slideDistance;
    }
}