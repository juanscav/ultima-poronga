using Unity.Netcode;
using UnityEngine;

public class DummySpawner : NetworkBehaviour
{
    // Identificador opcional (ya no se usa para obtener la instancia)
    public string enemyID;

    // Nuevo: asignar el prefab del enemigo desde el inspector
    public GameObject enemyPrefab;

    public Transform spawnPoint;
    public float respawnTime = 2f;

    private NetworkObject currentEnemy;
    private bool active = false;

    public void SetActive(bool value)
    {
        if (!IsServer) return;

        active = value;

        if (active)
            TrySpawn();
        else
            RemoveEnemy();
    }

    void Update()
    {
        if (!IsServer) return;
        if (!active) return;

        if (currentEnemy == null)
        {
            Invoke(nameof(TrySpawn), respawnTime);
        }
    }

    void TrySpawn()
    {
        if (!IsServer) return;
        if (!active || currentEnemy != null) return;

        if (enemyPrefab == null)
        {
            Debug.LogWarning($"No se ha asignado `enemyPrefab` para el spawner (id '{enemyID}'). Imposible spawnear.");
            return;
        }

        // Instanciar el prefab directamente en la escena (sin usar pool)
        var enemyGo = Object.Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        if (enemyGo == null)
        {
            Debug.LogWarning($"Falló la instanciación del prefab para id '{enemyID}'.");
            return;
        }

        // Obtener el componente NetworkObject del GameObject instanciado
        var netObj = enemyGo.GetComponent<NetworkObject>();
        if (netObj == null)
        {
            Debug.LogWarning($"El prefab instanciado para id '{enemyID}' no tiene NetworkObject. Destruyendo instancia.");
            Object.Destroy(enemyGo);
            return;
        }

        currentEnemy = netObj;

        // Asegurarse de que esté spawnado en la red (sólo en servidor)
        if (!currentEnemy.IsSpawned)
        {
            currentEnemy.Spawn();
        }
    }

    void RemoveEnemy()
    {
        if (!IsServer) return;

        if (currentEnemy != null)
        {
            // Despawning y destrucción sin utilizar pool
            if (currentEnemy.IsSpawned)
            {
                try
                {
                    currentEnemy.Despawn();
                }
                catch
                {
                    // En caso de que Despawn falle por alguna razón, seguimos intentando limpiar.
                }
            }

            // Destruir el GameObject asociado al NetworkObject
            if (currentEnemy.gameObject != null)
            {
                Object.Destroy(currentEnemy.gameObject);
            }

            currentEnemy = null;
        }
    }
}

