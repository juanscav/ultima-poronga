using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class BulletPool : NetworkBehaviour
{
    public static BulletPool Instance;

    public NetworkObject bulletPrefab;
    public int preloadCount = 20;

    private Queue<NetworkObject> pool = new Queue<NetworkObject>();

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        Instance = this;

        for (int i = 0; i < preloadCount; i++)
        {
            NetworkObject bullet = Instantiate(bulletPrefab);
            bullet.gameObject.SetActive(false);
            pool.Enqueue(bullet);
        }
    }

    public NetworkObject GetBullet(Vector3 pos, Quaternion rot)
    {
        NetworkObject bullet;

        if (pool.Count > 0)
            bullet = pool.Dequeue();
        else
            bullet = Instantiate(bulletPrefab);

        bullet.transform.position = pos;
        bullet.transform.rotation = rot;
        bullet.gameObject.SetActive(true);

        bullet.Spawn(true);

        return bullet;
    }

    public void ReturnBullet(NetworkObject bullet)
    {
        if (!bullet.IsSpawned) return;

        bullet.Despawn(false);
        bullet.gameObject.SetActive(false);
        pool.Enqueue(bullet);
    }



}


