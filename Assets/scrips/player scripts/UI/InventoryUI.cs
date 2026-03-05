using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class InventoryUI : MonoBehaviour
{
    public GameObject itemSlotPrefab;
    public Transform contentParent;

    void OnEnable()
    {
        RefreshInventory();
    }

    void RefreshInventory()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        if (PlayerInventory.Instance == null) return;

        var sortedItems = PlayerInventory.Instance.GetItems().OrderBy(x => x);

        foreach (int itemIndex in sortedItems)
        {
            ItemData data = ItemDatabase.GetItemDataByIndex(itemIndex);
            if (data != null)
                CreateItemSlot(data);
        }
    }

    void CreateItemSlot(ItemData data)
    {
        GameObject slot = Instantiate(itemSlotPrefab, contentParent);

        TextMeshProUGUI text = slot.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null)
            text.text = data.itemName;

        Image icon = slot.transform.Find("Icon")?.GetComponent<Image>();
        if (icon != null && data.icon != null)
            icon.sprite = data.icon;
    }
}
