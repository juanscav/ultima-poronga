using Unity.Netcode;
using UnityEngine;

public class PracticeZone1 : NetworkBehaviour
{
    public DummySpawner spawner;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!other.TryGetComponent<NetworkObject>(out var netObj)) return;

        if (netObj.IsOwner)
        {
            ActivateSpawnerServerRpc(true);
        }
        Debug.Log("spawn de practica activado");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!other.TryGetComponent<NetworkObject>(out var netObj)) return;

        if (netObj.IsOwner)
        {
            ActivateSpawnerServerRpc(false);
        }
        Debug.Log("spawn de practica desactivado");

    }

    [Rpc((SendTo)RpcDelivery.Reliable, InvokePermission = RpcInvokePermission.Everyone)]
    void ActivateSpawnerServerRpc(bool value)
    {
        spawner.SetActive(value);
    }
}
