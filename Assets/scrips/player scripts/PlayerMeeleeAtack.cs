using System.Globalization;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMeeleAttack : NetworkBehaviour
{
    private WeaponDataHolder WeaponDataHolder;
    private WeaponAttack currentWeaponAttack;
    private bool initialized = false;
    private float netDamage;
    private float netSpeed;
    private Animator animator;
    public bool isParry;
    public Collider parryZone;
    private BoxCollider ParryZone;
    public NetworkVariable<bool> isGuard =
        new NetworkVariable<bool>(false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        if (parryZone != null)
        {
            ParryZone = parryZone.GetComponent<BoxCollider>();
        }

        if (ParryZone != null)
        {
            Debug.Log("ParryZone encontrada");
        }
    }

    public void MeeleWeaponUpdate(GameObject currentWeapon)
    {
        WeaponDataHolder = currentWeapon.GetComponent<WeaponDataHolder>();
        currentWeaponAttack = currentWeapon.GetComponent<WeaponAttack>();
        isParry = false;
        netDamage = WeaponDataHolder.data.damage;
        netSpeed = WeaponDataHolder.data.fireRate;
    }

    private void Update()
    {
        if (!IsOwner) return; // solo el owner procesa input

        // Ataque: usar GetMouseButtonDown para disparar solo en el frame de pulsación
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("atack");
            animator.SetBool("block", false); // cancelar guard si hace falta al empezar el ataque
            StartweapontAtack();
        }

        // Guardia: Start en Down, End en Up
        if (Input.GetMouseButtonDown(1))
        {
            animator.SetBool("block", true);
            StartGuardServerRpc();
        }

        if (Input.GetMouseButtonUp(1))
        {
            animator.SetBool("block", false);
            EndGuardServerRpc();
        }
    }

    // =========================
    // ATAQUE
    // =========================
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void StartGuardServerRpc()
    {
        // Lógica local
        isParry = true;

        // Notificamos al servidor para activar la zona de parry y actualizar la NetworkVariable
        StartParryServerRpc();

        // En servidor programamos el fin del parry y notificamos a clientes
        Invoke(nameof(StopParryServerRpc), 0.7f);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]

    public void EndGuardServerRpc()
    {
        // No asignamos directamente a isGuard (NetworkVariable), pedimos al servidor que lo desactive
        isGuard.Value = false;

        StopParryServerRpc();
    }

    // PARRY//
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void StartParryServerRpc()
    {
        if (ParryZone == null) return;
        ParryZone.enabled = true;

        // Actualizar la NetworkVariable en el servidor (se propaga a todos)
        isGuard.Value = true;

        StartParryClientRpc();
    }

    [ClientRpc]
    void StartParryClientRpc()
    {
        if (ParryZone == null) return;
        ParryZone.enabled = true;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void StopParryServerRpc()
    {
        if (ParryZone == null) return;
        ParryZone.enabled = false;

        // Actualizar la NetworkVariable en el servidor (se propaga a todos)
        StopParryClientRpc();
    }

    [ClientRpc]
    void StopParryClientRpc()
    {
        if (ParryZone == null) return;
        ParryZone.enabled = false;
    }

    /// 
    /// Ataques
    /// 
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestAttackServerRpc()
    {
        WeaponAttack weapon = currentWeaponAttack;
        if (weapon == null) return;

        weapon.ServerStartAttack();
    }
    public void StartweapontAtack()
    {
        if (!IsOwner) return;
        RequestAttackServerRpc();
        Invoke(nameof(ResetTriggerAtaque),0.2f);
    }

    void ResetTriggerAtaque()
    {
        animator.ResetTrigger("atack");
    }

    public void WeaponAttackEnd()
    {
        RequestEndAttackServerRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestEndAttackServerRpc()
    {
        if (currentWeaponAttack == null) return;
        currentWeaponAttack.ServerEndAttack();
    }

}