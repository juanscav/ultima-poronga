using System.Collections.Generic;
using UnityEngine;

public static class WeaponDatabase
{
    private static Dictionary<int, WeaponData> weaponDatas = new Dictionary<int, WeaponData>();
    private static bool initialized = false;

    public static void Initialize()
    {
        if (initialized) return;

        GameObject[] loaded = Resources.LoadAll<GameObject>("Weapons");

        foreach (GameObject prefab in loaded)
        {
            WeaponDataHolder holder = prefab.GetComponent<WeaponDataHolder>();
            if (holder == null || holder.data == null)
            {
                Debug.LogWarning($"El prefab {prefab.name} no tiene WeaponDataHolder o WeaponData.");
                continue;
            }

            int index = holder.weaponIndex;

            if (weaponDatas.ContainsKey(index))
            {
                Debug.LogError($"WeaponDatabase: weaponIndex duplicado {index}");
                continue;
            }

            weaponDatas[index] = holder.data;
        }

        initialized = true;
    }

    public static WeaponData GetWeaponDataByIndex(int weaponIndex)
    {
        Initialize();

        if (weaponDatas.TryGetValue(weaponIndex, out WeaponData data))
            return data;

        Debug.LogError("WeaponDatabase: No se encontró WeaponData para weaponIndex " + weaponIndex);
        return null;
    }
}
