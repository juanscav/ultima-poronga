using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class enemyAttack : NetworkBehaviour
{

    private bool isDead = false;
    public Animator animator;
    public Collider colliderDeEspada;
    private bool isAttacking = false;
    private HashSet<ulong> hitPlayers = new HashSet<ulong>();
    public float enemyDamage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Desactivar el collider de la espada de forma segura.
        if (colliderDeEspada != null)
        {
            // Desactiva la funcionalidad del collider para que no registre impactos hasta el ataque.
            colliderDeEspada.enabled = false;

            // Si prefieres desactivar todo el GameObject en lugar del componente, usa:
            // colliderDeEspada.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning($"{nameof(colliderDeEspada)} no está asignado en el inspector para {gameObject.name}.");
        }
    }

    // Update is called once per frame
    public void AtackPlayer()
    {
        animator.ResetTrigger("parry");
        animator.SetTrigger("attack");
    }

    public void StartAttack()
    {
        isAttacking = true;
        colliderDeEspada.enabled = true;
        hitPlayers.Clear(); // limpiar para nuevo swing
    }

    public void EndAttack()
    {
        isAttacking = false;
        colliderDeEspada.enabled = false;
    }



    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer || !isAttacking) return;

        if (other.CompareTag("Player"))
        {
            NetworkObject netObj = other.GetComponent<NetworkObject>();
            if (netObj == null) return;

            ulong playerId = netObj.OwnerClientId;

            // ❌ ya lo golpeé en este ataque
            if (hitPlayers.Contains(playerId)) return;

            // ✅ primer golpe
            hitPlayers.Add(playerId);

            Debug.Log($"ENEMIGO GOLPEÓ al PlayerID: {playerId}");
            PlayerMeeleAttack guard = other.GetComponent<PlayerMeeleAttack>();
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (guard != null)
            {
                Debug.Log("guard encontrado");
            }

            if (guard.isGuard.Value)
            {
                Debug.Log("player IsGuard");
                if (stats.currentStamina.Value < 1)
                {
                    stats.TakeDamage(enemyDamage); // daño que quieras
                    Debug.Log("ataque bloqueado");
                    return;
                }
                if (stats.currentStamina.Value > 0)
                {
                    stats.UseStamina(1);
                    return;
                }
            }
            else
            {
                stats.TakeDamage(enemyDamage);
            }



        }

    }

    public void CancelAttack()
    {
        if (!IsServer) return;

        isAttacking = false;

        animator.ResetTrigger("attack");
        animator.SetTrigger("parry"); // o block

        Debug.Log("Ataque cancelado por parry");
    }



}
