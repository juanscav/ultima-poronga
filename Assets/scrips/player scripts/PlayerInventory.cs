using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;
    private HashSet<int> items = new HashSet<int>();

    private List<ItemData> onHitItems = new List<ItemData>();
    private List<ItemData> onKillItems = new List<ItemData>();
    private List<ItemData> onDamagedItems = new List<ItemData>();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddItem(int itemIndex)
    {
        if (items.Add(itemIndex))
        {
            Debug.Log($"Item {itemIndex} agregado");
            RecalculateStats();
            CacheActiveEffects();
        }
        else
            Debug.Log($"Item {itemIndex} ya existe en el inventario");
    }

    void RecalculateStats()
    {
        float totalDamage = 0;
        float totalSpeed = 0;
        float totalHealth = 0;

        foreach (int index in items)
        {
            ItemData data = ItemDatabase.GetItemDataByIndex(index);
            if (data != null)
            {
                totalDamage += data.damageBonus;
                totalSpeed += data.speedBonus;
                totalHealth += data.healthBonus;
            }
        }

        if (PlayerStats.Instance != null)
            PlayerStats.Instance.ApplyItemBonuses(totalDamage, totalSpeed, totalHealth);
    }

    void CacheActiveEffects()
    {
        onHitItems.Clear();
        onKillItems.Clear();
        onDamagedItems.Clear();

        foreach (int index in items)
        {
            ItemData data = ItemDatabase.GetItemDataByIndex(index);
            if (data == null) continue;

            switch (data.trigger)
            {
                case ItemTrigger.OnHit:
                    onHitItems.Add(data);
                    break;
                case ItemTrigger.OnKill:
                    onKillItems.Add(data);
                    break;
                case ItemTrigger.OnDamaged:
                    onDamagedItems.Add(data);
                    break;
            }
        }
    }

    public void TriggerOnHitEffects(GameObject enemy, float damage)
    {
        foreach (ItemData item in onHitItems)
            ExecuteEffect(item, enemy, damage);
    }

    public void TriggerOnKillEffects(GameObject enemy)
    {
        foreach (ItemData item in onKillItems)
            ExecuteEffect(item, enemy, 0);
    }

    public void TriggerOnDamagedEffects(GameObject attacker, float damage)
    {
        foreach (ItemData item in onDamagedItems)
            ExecuteEffect(item, attacker, damage);
    }

    void ExecuteEffect(ItemData item, GameObject target, float damage)
    {
        switch (item.effectType)
        {
            case ItemEffectType.Bleed:
                Debug.Log($"Aplicando Bleed de {item.effectValue} a {target.name}");
                // Implementar lógica de sangrado
                break;
            case ItemEffectType.Explosion:
                Debug.Log($"Creando explosión de {item.effectValue} en {target.name}");
                // Implementar lógica de explosión
                break;
            case ItemEffectType.Heal:
                Debug.Log($"Curando {item.effectValue} HP");
                // Implementar lógica de curación
                break;
            case ItemEffectType.Stun:
                Debug.Log($"Aturdiendo a {target.name} por {item.effectValue} segundos");
                // Implementar lógica de aturdimiento
                break;
            case ItemEffectType.Burn:
                Debug.Log($"Quemando a {target.name} con {item.effectValue} de daño");
                // Implementar lógica de quemadura
                break;
        }
    }

    public HashSet<int> GetItems()
    {
        return items;
    }
}
