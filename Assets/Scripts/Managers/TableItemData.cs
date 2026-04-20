using UnityEngine;

public class TableItemData : MonoBehaviour
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;
    [SerializeField] private string itemType = "Default";

    public string GetItemName() => itemName;
    public Sprite GetIcon() => icon;
    public string GetItemType() => itemType;
}