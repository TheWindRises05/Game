using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItem
{
    public string name;
    public Sprite icon;
    public string type;

    public InventoryItem(string name, Sprite icon, string type = "Default")
    {
        this.name = name;
        this.icon = icon;
        this.type = type;
    }
}

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance { get; private set; }

    [Header("背包 UI")]
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private GameObject inventoryItemPrefab;

    [Header("物品处理")]
    [SerializeField] private ZoomItem zoomItem;

    private List<InventoryItem> inventory = new List<InventoryItem>();
    public bool HasTelescope { get; private set; } = false;

    public static event System.Action<bool> OnTelescopeObtained;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddItem(string itemName, Sprite icon, string type = "Default")
    {
        InventoryItem data = new InventoryItem(itemName, icon, type);
        inventory.Add(data);

        Debug.Log($"AddItem: {itemName}");
        if (itemName.Contains("放大镜") || itemName.Contains("望远镜"))
        {
            Debug.Log("Telescope obtained!");
            HasTelescope = true;
            OnTelescopeObtained?.Invoke(true);
        }

        UpdateInventoryUI(data);
    }

    private void UpdateInventoryUI(InventoryItem data)
    {
        if (inventoryGrid == null || inventoryItemPrefab == null) return;

        GameObject newItem = Instantiate(inventoryItemPrefab, inventoryGrid);
        ItemSlot slot = newItem.GetComponent<ItemSlot>();
        if (slot != null)
        {
            slot.Setup(data.name, data.icon);
        }
    }

    public void UseTelescope()
    {
        CloseAllUI();
        zoomItem?.Use();
    }

    private void CloseAllUI()
    {
        InteractableObject[] interactables = FindObjectsOfType<InteractableObject>();
        foreach (var obj in interactables)
        {
            obj.CloseUI();
        }
    }
}