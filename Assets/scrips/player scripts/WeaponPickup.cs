using UnityEngine;
using Unity.Netcode;

public class WeaponPickup : NetworkBehaviour
{
    // El server lo setea cuando un arma es tomada
    public ulong CurrentOwnerClientId = 0;
}
