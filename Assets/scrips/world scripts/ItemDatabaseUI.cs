using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDatabaseUI : MonoBehaviour
{
    public GameObject itemButtonPrefab;
    public Transform contentParent;

    void Start()
    {
        ItemDatabase.Initialize();
        DisplayAllItems();
    }

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void DisplayAllItems()
    {
        for (int i = 0; i < 100; i++)
        {
            ItemData data = ItemDatabase.GetItemDataByIndex(i);
            if (data != null)
                CreateItemButton(i, data);
        }
    }

    void CreateItemButton(int index, ItemData data)
    {
        GameObject btn = Instantiate(itemButtonPrefab, contentParent);
        Debug.Log($"Botón creado: {btn.name}, activo: {btn.activeInHierarchy}");
        
        TextMeshProUGUI text = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null)
            text.text = data.itemName;

        Image icon = btn.transform.Find("Icon")?.GetComponent<Image>();
        if (icon != null && data.icon != null)
            icon.sprite = data.icon;

        Button button = btn.GetComponent<Button>();
        if (button == null)
            button = btn.GetComponentInChildren<Button>();
            
        if (button != null)
        {
            Debug.Log($"Button encontrado en {button.gameObject.name}, interactable: {button.interactable}");
            button.onClick.AddListener(() => OnItemSelected(index));
        }
        else
            Debug.LogError($"El prefab {itemButtonPrefab.name} no tiene componente Button!");
    }

    void OnItemSelected(int itemIndex)
    {
        if (PlayerInventory.Instance != null)
            PlayerInventory.Instance.AddItem(itemIndex);
    }
}
