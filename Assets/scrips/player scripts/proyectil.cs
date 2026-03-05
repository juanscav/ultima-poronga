using Unity.Netcode;
using UnityEngine;

public class NetworkBullet : NetworkBehaviour
{
    public Rigidbody rb;
    public Collider hitbox;

    private float bulletDamage;
    private float bulletSpeed;
    private ulong attackerClientId;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        hitbox = GetComponent<Collider>();
    }
    

    // Publica la intención; el cliente llama esto y el servidor ejecuta la inicialización real.
    public void Fire(Vector3 dir, Collider ownerCollider, float damage, float speed, ulong attackerId)
    {
        attackerClientId = attackerId;
        // Predicción visual local inmediata para feedback del jugador:
        transform.forward = dir.normalized;
        rb.linearVelocity = dir.normalized * speed;
        if (ownerCollider != null)
            Physics.IgnoreCollision(hitbox, ownerCollider, true);
        Debug.Log("info de bala enviada al proyectil");
        // Si no somos servidor, solicitamos al servidor que inicialice la bala.
        if (!IsServer)
        {
            ulong ownerNetId = 0;
            if (ownerCollider != null)
            {
                var ownerNetObj = ownerCollider.GetComponentInParent<NetworkObject>();
                if (ownerNetObj != null) ownerNetId = ownerNetObj.NetworkObjectId;
            }

            FireServerRpc(dir, ownerNetId, damage, speed, attackerId);
            return;
        }

        // Si ya somos servidor (ej. host o llamada directa), inicializamos localmente.
        InitializeOnServer(dir, ownerCollider, damage, speed, attackerId);
    }

    // Reemplaza el atributo [ServerRpc(RequireOwnership = false)] por el nuevo atributo recomendado.
    // Usa [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] para permitir que cualquier cliente invoque este RPC.
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void FireServerRpc(Vector3 dir, ulong ownerNetworkId, float damage, float speed, ulong attackerId)
    {
        Collider ownerCol = null;
        if (ownerNetworkId != 0 && NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(ownerNetworkId, out var netObj))
        {
            ownerCol = netObj.GetComponentInChildren<Collider>();
        }
        Debug.Log("fire server a initialize");

        InitializeOnServer(dir, ownerCol, damage, speed, attackerId);
        Debug.Log("fireserver completo");
    }

    private void InitializeOnServer(Vector3 dir, Collider ownerCollider, float damage, float speed, ulong attackerId)
    {
        // Asignar valores en el servidor (autoridad)
        bulletDamage = damage;
        bulletSpeed = speed;
        attackerClientId = attackerId;

        // Reiniciar física
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        ulong ownerNetId = 0;
        if (ownerCollider != null)
        {
            var ownerNetObj = ownerCollider.GetComponentInParent<NetworkObject>();
            if (ownerNetObj != null) ownerNetId = ownerNetObj.NetworkObjectId;

            Physics.IgnoreCollision(hitbox, ownerCollider, true);
        }

        transform.forward = dir.normalized;
        rb.linearVelocity = dir.normalized * bulletSpeed;

        // Informar a todos los clientes (visual) para que repliquen la velocidad/rotación localmente.
        // El servidor es el único que debe invocar este RPC.
        InitializeClientRpc(dir, ownerNetId, bulletSpeed);
    }

    // ClientRpc: el servidor notifica a los clientes cómo deben visualizar la bala.
    // Solución: usar [ClientRpc] en lugar de la variante con SendTo.Clients que provoca CS0117.
    [ClientRpc]
    private void InitializeClientRpc(Vector3 dir, ulong ownerNetworkId, float speed)
    {
        Collider ownerCol = null;
        if (ownerNetworkId != 0 && NetworkManager.Singleton != null &&
            NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(ownerNetworkId, out var netObj))
        {
            ownerCol = netObj.GetComponentInChildren<Collider>();
        }

        if (ownerCol != null)
            Physics.IgnoreCollision(hitbox, ownerCol, true);

        transform.forward = dir.normalized;
        rb.linearVelocity = dir.normalized * speed;
    }

    // SOLO EL SERVIDOR DETECTA COLISIONES
    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (other.CompareTag("Enemy"))
        {
            var enemyHealth = other.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null) return;

            enemyHealth.TakeDamage(bulletDamage, attackerClientId);
            Debug.Log("Enemy hit for " + bulletDamage + " damage.");
        }

        // Volver al pool
        BulletPool.Instance.ReturnBullet(NetworkObject);
    }
}