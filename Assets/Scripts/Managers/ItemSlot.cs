using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text nameText;

    public void Setup(string itemName, Sprite icon)
    {
        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.sprite = icon;
        }
        if (nameText != null)
            nameText.text = itemName;
    }
}