using UnityEngine;
using Unity.Netcode;

public class DamagePopupManager : NetworkBehaviour
{
    public static DamagePopupManager Instance;
    public GameObject damagePopupPrefab;
    public Canvas worldCanvas;

    void Awake()
    {
        Instance = this;
    }

    public void ShowDamageLocal(Transform enemy, float damage)
    {
        GameObject popup = Instantiate(damagePopupPrefab, enemy.position, Quaternion.identity, worldCanvas.transform);
        popup.GetComponent<DamagePopup>().Setup(damage, enemy);
    }

    [ClientRpc]
    public void ShowDamageClientRpc(NetworkObjectReference enemyRef, float damage, ClientRpcParams clientRpcParams)
    {
        if (enemyRef.TryGet(out NetworkObject enemyNetObj))
        {
            ShowDamageLocal(enemyNetObj.transform, damage);
        }
    }
}
