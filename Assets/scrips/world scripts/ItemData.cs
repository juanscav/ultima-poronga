using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/ItemData")]
public class ItemData : ScriptableObject
{
    public int itemIndex;
    public string itemName;
    public Sprite icon;
    public string description;

    [Header("Stats Pasivos")]
    public float damageBonus;
    public float speedBonus;
    public float healthBonus;

    [Header("Efectos Activos")]
    public ItemTrigger trigger;
    public ItemEffectType effectType;
    public float effectValue;
}
