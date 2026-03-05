using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[System.Serializable]
public class EnemyPoolEntry
{
    public string id;
    public NetworkObject prefab;
    public int amount = 5;
}

public class EnemyPool : NetworkBehaviour
{
    public static EnemyPool Instance;

    public EnemyPoolEntry[] enemies;

    private Dictionary<string, Queue<NetworkObject>> pool =
        new Dictionary<string, Queue<NetworkObject>>();

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        if (Instance == null)
            Instance = this;

        foreach (var entry in enemies)
        {
            Queue<NetworkObject> queue = new Queue<NetworkObject>();

            for (int i = 0; i < entry.amount; i++)
            {
                NetworkObject obj = Instantiate(entry.prefab);
                obj.gameObject.SetActive(false);
                obj.Spawn(false); // spawn sin mostrar
                obj.Despawn(false);

                queue.Enqueue(obj);
            }

            pool.Add(entry.id, queue);
        }
    }

    public NetworkObject GetEnemy(string id, Vector3 pos, Quaternion rot)
    {
        if (!IsServer) return null;

        if (!pool.ContainsKey(id)) return null;
        if (pool[id].Count == 0) return null;

        NetworkObject enemy = pool[id].Dequeue();
        enemy.transform.SetPositionAndRotation(pos, rot);
        enemy.gameObject.SetActive(true);
        enemy.Spawn(true);

        return enemy;
    }

    public void ReturnEnemy(string id, NetworkObject enemy)
    {
        if (!IsServer) return;

        enemy.Despawn(false);
        enemy.gameObject.SetActive(false);
        pool[id].Enqueue(enemy);
    }
}

