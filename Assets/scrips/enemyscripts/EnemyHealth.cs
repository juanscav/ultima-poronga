using Unity.Netcode;
using UnityEngine;

public class EnemyHealth : NetworkBehaviour
{
    public string enemyID;

    [SerializeField] private float maxHealth = 100f;

    private NetworkVariable<float> currentHealth =
        new NetworkVariable<float>(
            100f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            currentHealth.Value = maxHealth;
    }

    // 🔴 SOLO EL SERVER MODIFICA VIDA
    public void TakeDamage(float damage, ulong attackerClientId)
    {
        if (!IsServer) return;

        Debug.Log("TAKEDAMAGE ENEMY IsServer=" + IsServer + " IsOwner=" + IsOwner);

        currentHealth.Value -= damage;

        Debug.Log($"[SERVER] Enemigo recibió {damage} de daño. Vida: {currentHealth.Value}");

        // Mostrar daño solo al atacante
        if (DamagePopupManager.Instance != null)
        {
            ClientRpcParams clientRpcParams = new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[] { attackerClientId }
                }
            };
            ShowDamageClientRpc(damage, clientRpcParams);
        }

        if (currentHealth.Value <= 0f)
            Die();
    }

    [ClientRpc]
    private void ShowDamageClientRpc(float damage, ClientRpcParams clientRpcParams = default)
    {
        if (DamagePopupManager.Instance != null)
        {
            DamagePopupManager.Instance.ShowDamageLocal(transform, damage);
        }
    }

    private void Die()
    {
        Debug.Log("[SERVER] Enemigo muerto");
        GetComponent<NetworkObject>().Despawn();
    }
}
