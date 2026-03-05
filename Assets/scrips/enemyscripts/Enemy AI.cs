using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAIEsqueleto : NetworkBehaviour
{
    private NavMeshAgent agent;
    public enemyAttack enemyAttack;

    [SerializeField] private float updateRate = 0.5f; // cada cuánto se actualiza el objetivo

    [Header("Distancia")]
    [SerializeField] private float attackDistance = 2f; // distancia a la que consideramos "cerca" al jugador


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (IsServer)
        {
            InvokeRepeating(nameof(UpdateTarget), 0f, updateRate);
        }
    }
    void UpdateTarget()
    {
        if (!IsServer) return; // Solo el servidor controla la IA

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        if (players.Length == 0)
            return;

        Transform closestPlayer = null;
        float shortestDistance = Mathf.Infinity;

        foreach (GameObject player in players)
        {
            float dist = Vector3.Distance(transform.position, player.transform.position);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                closestPlayer = player.transform;
            }
        }

        if (closestPlayer != null)
        {
            agent.SetDestination(closestPlayer.position);

            // Condicional: si la distancia al jugador es menor o igual a `attackDistance`
            // entonces mandar una señal al `Animator`. Usamos un parámetro booleano llamado
            // "isNearPlayer" (asegúrate de que exista en el controlador de animaciones).
            bool isNear = shortestDistance <= attackDistance;

            if (isNear)
            {
                enemyAttack.AtackPlayer();
            }
        }
    }
}


