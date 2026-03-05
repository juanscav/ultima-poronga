using System.Collections.Generic;
using UnityEngine;

public static class ItemDatabase
{
    private static Dictionary<int, ItemData> itemDatas = new Dictionary<int, ItemData>();
    private static bool initialized = false;

    public static void Initialize()
    {
        if (initialized) return;

        ItemData[] loaded = Resources.LoadAll<ItemData>("Items");

        foreach (ItemData data in loaded)
        {
            if (data == null)
            {
                Debug.LogWarning("ItemData null encontrado.");
                continue;
            }

            int index = data.itemIndex;

            if (itemDatas.ContainsKey(index))
            {
                Debug.LogError($"ItemDatabase: itemIndex duplicado {index}");
                continue;
            }

            itemDatas[index] = data;
        }

        initialized = true;
    }

    public static ItemData GetItemDataByIndex(int itemIndex)
    {
        Initialize();

        if (itemDatas.TryGetValue(itemIndex, out ItemData data))
            return data;

        return null;
    }
}
