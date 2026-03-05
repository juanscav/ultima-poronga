using UnityEngine;

public class WeaponDataHolder : MonoBehaviour
{
    [Tooltip("Referenciar el ScriptableObject con el weaponName y offsets")]
    public WeaponData data;
    public int weaponIndex;
    public Transform weaponMuzzle;
    public bool isRanged;
    public bool isHitscan;
}