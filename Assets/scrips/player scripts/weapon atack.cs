using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class WeaponAttack : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider hitbox;
    [SerializeField] private WeaponData data;
    private HashSet<ulong> hitEnemies = new HashSet<ulong>();
    [SerializeField] private float attackDuration = 0.3f;

    private bool isAttacking = false;
    private float lastAttackTime;

    private void Awake()
    {

        if (data == null)
            Debug.LogError("No se encontró WeaponData en el arma.");
        if (rb == null)
            Debug.LogError("No se encontró Rigidbody en el arma.");
        if (hitbox == null)
            Debug.LogError("No se encontró BoxCollider en el arma.");

        Debug.Log($"IsOwner: {IsOwner} | OwnerClientId: {OwnerClientId}");

    }


    public void ServerStartAttack()
    {
        Debug.Log("ataque iniciado en arma");

        hitEnemies.Clear();
        isAttacking = true;
        hitbox.enabled = true; 
        Debug.Log("ataque iniciado en arma is server");

    }
    public void ServerEndAttack()
    {
        hitbox.enabled = false;
        isAttacking = false;
        Debug.Log("ataque terminado en arma");
    }





    // SOLO EL SERVIDOR DETECTA COLISIONES
    private void OnTriggerEnter(Collider other)
    {

        Debug.Log("coliciono localmente con" + other);
        if (!isAttacking) return;
        Debug.Log("coliciono en server con" + other);

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("enemigo impactado");


            var enemyHealth = other.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null) return;

            enemyHealth.TakeDamage(data.damage,OwnerClientId);
        }

    }

}

