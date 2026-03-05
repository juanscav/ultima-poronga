using Unity.Netcode;
using UnityEngine;

public class parryScript : NetworkBehaviour
{
    public Collider Collider;

    void Awake()
    {
        GetComponent<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

      //  Debug.Log("COLISION local CON: " + other.name);

        if (!other.CompareTag("EnemyWeapon")) return;

        // le avisa al server
        TryParryServerRpc(other.GetComponentInParent<NetworkObject>().NetworkObjectId);
        Debug.Log("intentando cancelar ataque");

    }
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void TryParryServerRpc(ulong enemyId)
    {
        NetworkObject enemyObj = NetworkManager.Singleton.SpawnManager.SpawnedObjects[enemyId];
        enemyAttack enemy = enemyObj.GetComponent<enemyAttack>();

        enemy.CancelAttack();
    }

}
