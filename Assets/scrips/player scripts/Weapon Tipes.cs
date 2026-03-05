using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class MeleeWeaponDamageScript : MonoBehaviour
{

    [SerializeField] private Transform weaponHolder; // Donde se instancian las armas
    private WeaponData currentWeaponReference;
    private HashSet<Collider> enemiesHit = new HashSet<Collider>();

    public enum WeaponType
    {
        Pistol,
        Rifle,
        Shotgun,
        Sniper,
        Melee,
        Grenade,
        GreatSword,
        oneHandedSword,
    }








}
