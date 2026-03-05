using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Tooltip("Identificador único/estable del arma. Debe coincidir con el prefab local en Resources/Weapons/")]
    public string weaponName;
    public int weaponIndex;

    [Header("Offsets al equipar")]
    public Vector3 handOffsetPosition;
    public Quaternion handOffsetRotation; // usar UnityEngine.Quaternion
    public Vector3 handScale = Vector3.one;

    [Header("Stats (opcionales)")]
    public int damage = 10;
    public float fireRate = 0.5f;
    public float bulletSpeed = 20f;
    public float bulletSpread;
    public float proyectiles;

    public RuntimeAnimatorController animatorController;
    public GameObject worldPrefab;
    public GameObject handPrefab;
    public bool weaponBlock;
    public bool IsRanged;
    public bool ishitscan;

    public Transform muzzle { get; internal set; }
}
