using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class EnemySpawner : NetworkBehaviour
{
    [Header("Prefabs de Enemigos")]
    public List<GameObject> enemyPrefabs; // Prefabs arrastrados manualmente

    [Header("Opciones de Spawn")]
    public float spawnInterval = 5f;
    public Transform[] spawnPoints;

    private float timer;

    private void Update()
    {
        if (!IsServer) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRandomEnemy();
        }
    }

    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0)
        {
            Debug.LogWarning("No hay prefabs de enemigos asignados.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No hay puntos de spawn definidos.");
            return;
        }

        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        if (enemyPrefab.GetComponent<NetworkObject>() == null)
        {
            Debug.LogError($"El prefab {enemyPrefab.name} no tiene NetworkObject.");
            return;
        }

        GameObject enemyInstance = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        NetworkObject netObj = enemyInstance.GetComponent<NetworkObject>();

        Debug.Log($"Spawneando enemigo: {enemyPrefab.name}");
        netObj.Spawn(); // Esto lo sincroniza con todos los clientes
    }
}
