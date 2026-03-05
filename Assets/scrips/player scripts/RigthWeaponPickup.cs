
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerWeaponPickup : NetworkBehaviour
{
    [Header("Root de armas (hijas del jugador)")]
    public GameObject weaponsRoot1;
    public GameObject weaponsRoot2;
    public GameObject CurrentWeaponRoot;

    [Header("Input")]
    public KeyCode interact = KeyCode.E;
    public KeyCode dropkey = KeyCode.G;
    public KeyCode changeActiveRoot = KeyCode.Q;
    [SerializeField] private Animator animator;

    private GameObject armaActual;
    private GameObject arma1;
    private int currentWeaponIndex;
    private GameObject arma2;
    private int currentWeaponIndex2;


    private WeaponAttack currentWeaponAttack;
    private WeaponDataHolder WeaponDataHolder1;
    private WeaponDataHolder WeaponDataHolder2;
    private WeaponDataHolder newWeaponDataHolder;
    private WeaponData CurrentData;
    public PlayerMeeleAttack playerMeeleAttack;
    public PlayerRangedAttack PlayerRangedAttack;
    public RaycastWeapon raycastWeapon;
    public NetworkVariable<int> currentWeaponSlot = new NetworkVariable<int>();

    //public Collider parryZone;
    //private bool isGuard = false;
    //private bool isParry = false;
    private bool WeaponCanBlock = false;

    // marca arma instanciada en runtime
    private class InstancedWeaponMarker : MonoBehaviour
    {
        public int originalIndex;
    }

    // arma del mundo en rango
    private NetworkObject weaponInRange;

    // 0 = Unarmed
    public NetworkVariable<int> equippedWeaponIndex =
        new NetworkVariable<int>(
            0,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );
    //==========
    // Spawn
    //========

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            currentWeaponSlot.Value = 1;
    }
    // =========================
    // TRIGGERS
    // =========================


    private void OnTriggerEnter(Collider other)
    {
        if (!IsOwner) return;

        if (other.CompareTag("Weapon"))
        {
            NetworkObject net = other.GetComponent<NetworkObject>();
            if (net != null)
                weaponInRange = net;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsOwner) return;

        NetworkObject net = other.GetComponent<NetworkObject>();
        if (net != null && weaponInRange == net)
            weaponInRange = null;
    }

    // =========================
    // INPUT
    // =========================

    private void Start()
    {
        CurrentWeaponRoot = weaponsRoot1;
        EnsureUnarmedDefaults();
    }

    private void EnsureUnarmedDefaults()
    {
        WeaponData unarmedWeaponData = WeaponDatabase.GetWeaponDataByIndex(0);
        if (unarmedWeaponData == null)
            return;

        // No asumimos que WeaponDataHolder1/2 estén asignados aún (evita NRE).
        // Si existe un arma actual, seteamos CurrentData/anim.
        if (CurrentData == null)
            CurrentData = unarmedWeaponData;

        if (animator != null)
            animator.runtimeAnimatorController = unarmedWeaponData.animatorController;
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        if (weaponInRange != null && Input.GetKeyDown(interact))
        {
            RequestPickupServerRpc(weaponInRange.NetworkObjectId);
            weaponInRange = null;
        }

        if (Input.GetKeyDown(dropkey))
            RequestDropWeaponServerRpc();

        if (Input.GetKeyDown(changeActiveRoot))
            ChangeWeaponRootServerRpc();
    }
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]

    private void ChangeWeaponRootServerRpc(RpcParams rpcParams = default)
    {
        if (!IsServer)
            return;

        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        int nextSlot = currentWeaponSlot.Value == 1 ? 2 : 1;

        currentWeaponSlot.Value = nextSlot;

        bool slot2 = nextSlot == 2;

        weaponsRoot2.SetActive(slot2);
        weaponsRoot1.SetActive(!slot2);
        CurrentWeaponRoot = slot2 ? weaponsRoot2 : weaponsRoot1;

        armaActual = slot2 ? arma2 : arma1;
        newWeaponDataHolder = slot2 ? WeaponDataHolder2 : WeaponDataHolder1;

        if (newWeaponDataHolder != null)
            CurrentData = newWeaponDataHolder.data;

        // si no hay arma en ese slot todavía, caemos a unarmed
        if (CurrentData == null)
            CurrentData = WeaponDatabase.GetWeaponDataByIndex(0);

        equippedWeaponIndex.Value = CurrentData != null ? CurrentData.weaponIndex : 0;

        ChangeWeaponRootClientRpc(nextSlot);
        UpdateWeaponLocal(equippedWeaponIndex.Value);
    }

    [ClientRpc]
    private void ChangeWeaponRootClientRpc(int slot)
    {
        bool slot2 = slot == 2;

        weaponsRoot2.SetActive(slot2);
        weaponsRoot1.SetActive(!slot2);
        CurrentWeaponRoot = slot2 ? weaponsRoot2 : weaponsRoot1;

        armaActual = slot2 ? arma2 : arma1;
        newWeaponDataHolder = slot2 ? WeaponDataHolder2 : WeaponDataHolder1;
    }



    // =========================
    // SERVER
    // =========================

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestPickupServerRpc(ulong weaponNetId, RpcParams rpc = default)
    {
        if (!IsServer)
            return;

        if (rpc.Receive.SenderClientId != OwnerClientId)
            return;

        Debug.Log($"[Server] RequestPickupServerRpc weaponNetId={weaponNetId} for player {OwnerClientId}");

        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects
            .TryGetValue(weaponNetId, out NetworkObject netObj))
        {
            if (weaponNetId == 0)
            {
                Debug.Log("unarmed");
            }
            else
            { 
            Debug.LogError($"[Server] No se encontró NetworkObject spawnado con id {weaponNetId}");
            return;
            }
        }

        if (netObj == null)
        {
            if (weaponNetId == 0)
            {
                Debug.Log("unarmed");
            }
            else
            {
                Debug.LogError("[Server] netObj es null tras TryGetValue (imposible?), abortando.");
                return;
            }
        }

        WeaponDataHolder holder = netObj.GetComponent<WeaponDataHolder>();
        if (holder == null)
        {
            // Información adicional para debug: listar componentes del objeto
            var comps = netObj.gameObject.GetComponents<Component>();
            string compNames = "";
            foreach (var c in comps) compNames += c.GetType().Name + " ";
            Debug.LogError($"[Server] El arma del mundo NO tiene WeaponDataHolder. GameObject: '{netObj.gameObject.name}'. Componentes: {compNames}");
            return;
        }
        // Si hay un arma equipada en el slot actual, dropearla primero (server-side).
        if (armaActual != null && equippedWeaponIndex.Value != 0)
            RequestDropWeaponServerRpc(rpc);

        int weaponIndex = holder.weaponIndex;
        GameObject handPrefab = null;
        if (holder.data != null)
        {
            handPrefab = holder.data.handPrefab;
            if (handPrefab == null)
            {
                Debug.LogWarning($"[Server] WeaponData existe pero handPrefab es null. WeaponData.name='{holder.data.name}' weaponIndex={weaponIndex}. Intentando fallback a holder.gameObject.");
            }
        }
        else
        {
            Debug.LogWarning($"[Server] holder.data es null en WeaponDataHolder del objeto '{netObj.gameObject.name}'. Intentando fallback a holder.gameObject.");
        }

        // FALLBACK: si no hay handPrefab, usar el gameObject del holder / netObj como plantilla visual
        if (handPrefab == null)
        {
            // preferimos usar el gameObject donde está el holder (puede ser el mismo que netObj.gameObject)
            handPrefab = holder.gameObject;
            if (handPrefab != null)
            {
                Debug.Log($"[Server] Usando fallback visual: '{handPrefab.name}' como plantilla para instanciar.");
            }
        }

        if (handPrefab == null)
        {
            Debug.LogError($"WeaponData (index {weaponIndex}) NO tiene asignado handPrefab y no hay fallback posible. Revisa el prefab usado por el NetworkManager.");
            return;
        }

        // Borrar instancia previa (solo si es arma instanciada runtime) para evitar duplicados.
        if (armaActual != null)
        {
            var prevMarker = armaActual.GetComponent<InstancedWeaponMarker>();
            if (prevMarker != null)
                Destroy(armaActual);
        }

        // Instanciar copia del handPrefab como hijo de weaponsRoot (no conservar posición mundial)
        GameObject NewWeapon = Instantiate(handPrefab, CurrentWeaponRoot.transform, false);
        var marker = NewWeapon.AddComponent<InstancedWeaponMarker>();
        marker.originalIndex = weaponIndex;

        // Colocar en local pos/rotación/escala según offsets del arma (si hay datos válidos)
        if (holder.data != null)
        {
            NewWeapon.transform.localPosition = holder.data.handOffsetPosition;
            NewWeapon.transform.localRotation = holder.data.handOffsetRotation;
            NewWeapon.transform.localScale = holder.data.handScale;
        }
        else
        {
            NewWeapon.transform.localPosition = Vector3.zero;
            NewWeapon.transform.localRotation = Quaternion.identity;
            NewWeapon.transform.localScale = Vector3.one;
        }

        //// Eliminar NetworkObject de la copia para evitar conflictos de red
        //NetworkObject netComp = NewWeapon.GetComponent<NetworkObject>();
        //if (netComp != null)
        //    Destroy(netComp);
        CurrentData = holder.data;
        // Eliminar/neutralizar NetworkTransform si existe (evita que la copia sea movida por la red)
        var nt = NewWeapon.GetComponent<Unity.Netcode.Components.NetworkTransform>();
        if (nt != null)
            Destroy(nt);


        // Despawn del arma del mundo original
        netObj.Despawn(true);

        Debug.Log($"[Server] Weapon picked up and instanced locally at slot (original index {weaponIndex}). Source object: '{netObj.gameObject.name}'");
        SetWeaponAnimator(holder.weaponIndex);   
        //UpdateWeaponVisibility(weaponIndex);
        armaActual = NewWeapon;
        currentWeaponAttack = armaActual.GetComponent<WeaponAttack>();

        // Notificar clientes para que creen su copia visual correspondiente
        requestPickUpClientRpc(weaponIndex, NewWeapon.transform.localPosition, NewWeapon.transform.localRotation, NewWeapon.transform.localScale, currentWeaponSlot.Value);
        StartCoroutine(WaitForWeaponReady());
    }


    private IEnumerator WaitForWeaponReady()
    {
        yield return new WaitUntil(() =>
            armaActual != null &&
            armaActual.TryGetComponent(out WeaponDataHolder h) &&
            h.weaponMuzzle != null
        );

        newWeaponDataHolder = armaActual.GetComponent<WeaponDataHolder>();
        if (newWeaponDataHolder != null)
        {
            equippedWeaponIndex.Value = newWeaponDataHolder.weaponIndex;
            CurrentData = newWeaponDataHolder.data;
        }
        else
        {
            equippedWeaponIndex.Value = 0;
            CurrentData = WeaponDatabase.GetWeaponDataByIndex(0);
        }

        WeaponUpdateServerRpc(equippedWeaponIndex.Value);
    }

    //
    // weapon pick up del client
    //

    [ClientRpc]
    private void requestPickUpClientRpc(
        int weaponIndex,
        Vector3 localPosition,
        Quaternion localRotation,
        Vector3 localScale,
        int slot,
        ClientRpcParams rpcParams = default)
    {
        WeaponData data = WeaponDatabase.GetWeaponDataByIndex(weaponIndex);
        if (data == null || data.handPrefab == null)
            return;

        // Asegurar que el cliente instancie en el slot correcto (no depende de estado local previo)
        bool slot2 = slot == 2;
        weaponsRoot2.SetActive(slot2);
        weaponsRoot1.SetActive(!slot2);
        CurrentWeaponRoot = slot2 ? weaponsRoot2 : weaponsRoot1;

        // 🔴 BORRAR SOLO el arma previa (evita duplicados pero no rompe otros hijos del root)
        if (armaActual != null)
        {
            var prevMarker = armaActual.GetComponent<InstancedWeaponMarker>();
            if (prevMarker != null)
                Destroy(armaActual);
        }

        GameObject clone = Instantiate(data.handPrefab, CurrentWeaponRoot.transform, false);

        clone.transform.localPosition = localPosition;
        clone.transform.localRotation = localRotation;
        clone.transform.localScale = localScale;

        var marker = clone.AddComponent<InstancedWeaponMarker>();
        marker.originalIndex = weaponIndex;

        // equippedWeaponIndex.Value = weaponIndex;
        if (!slot2)
        {
            armaActual = clone;
            arma1 = clone;
            currentWeaponIndex = data.weaponIndex;
            WeaponDataHolder1 = clone.GetComponent<WeaponDataHolder>();
            newWeaponDataHolder = WeaponDataHolder1;
        }
        else
        {
            armaActual = clone;
            arma2 = clone;
            currentWeaponIndex2 = data.weaponIndex;
            WeaponDataHolder2 = clone.GetComponent<WeaponDataHolder>();
            newWeaponDataHolder = WeaponDataHolder2;
        }
        currentWeaponAttack = armaActual.GetComponent<WeaponAttack>();
        CurrentData = data;
        
        UpdateWeaponLocal(weaponIndex);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestDropWeaponServerRpc(RpcParams rpc = default)
    {
        if (!IsServer)
            return;

        if (rpc.Receive.SenderClientId != OwnerClientId)
            return;

        int weaponIndex = equippedWeaponIndex.Value;

        // Unarmed no se dropea
        if (weaponIndex == 0)
            return;
        // Buscar el arma equipada en el root del jugador
        if (CurrentWeaponRoot == null)
        {
            Debug.LogError("No se encontró el arma equipada en" + CurrentWeaponRoot);
            return;
        }

        WeaponDataHolder holder = armaActual.GetComponent<WeaponDataHolder>();
        newWeaponDataHolder = holder;

        if (holder == null || holder.data == null)
        {
            Debug.LogError("El arma equipada NO tiene WeaponDataHolder o WeaponData");
            return;
        }

        GameObject worldPrefab = holder.data.worldPrefab;
        Debug.Log("worldprefab encontrado");
        if (worldPrefab == null)
        {
            Debug.LogError($"WeaponData {holder.data.name} no tiene worldPrefab asignado");
            return;
        }

        Vector3 dropPos = transform.position + transform.forward * 1.2f + Vector3.up * 0.3f;
        GameObject spawned = Instantiate(worldPrefab, dropPos, Quaternion.identity);

        NetworkObject netObj = spawned.GetComponent<NetworkObject>();
        if (netObj == null)
        {
            Debug.LogError("El worldPrefab NO tiene NetworkObject en el root");
            Destroy(spawned);
            return;
        }

        netObj.Spawn();
        Debug.Log("worldPrefab prefab spawnea");
        // Si el arma equipada fue instanciada en runtime, destruirla; si era plantilla en escena, dejarla y desactivarla por UpdateWeaponVisibility
        
        Destroy(armaActual.gameObject);

        // Volver a Unarmed
        equippedWeaponIndex.Value = 0;
        CurrentData = WeaponDatabase.GetWeaponDataByIndex(0);

        WeaponCanBlock = false;

        dropWeaponClientRpc();
    }
    [ClientRpc]
    private void dropWeaponClientRpc()
    {
        Destroy(armaActual.gameObject);
        WeaponData unarmedWeaponData = WeaponDatabase.GetWeaponDataByIndex(0);
        SetWeaponAnimator(unarmedWeaponData.weaponIndex);
        WeaponCanBlock = false;

    }
    private void UpdateWeaponLocal(int WeaponIndex)
    {
        Debug.Log($"UpdateWeaponLocal llamado. IsOwner: {IsOwner}, IsServer: {IsServer}, armaActual: {(armaActual != null ? armaActual.name : "NULL")}");
        
        if (newWeaponDataHolder == null)
            newWeaponDataHolder = armaActual != null ? armaActual.GetComponent<WeaponDataHolder>() : null;

        if (newWeaponDataHolder == null)
        {
            Debug.LogWarning($"newWeaponDataHolder es NULL. IsOwner: {IsOwner}");
            CurrentData = WeaponDatabase.GetWeaponDataByIndex(0);
            SetWeaponAnimator(CurrentData != null ? CurrentData.weaponIndex : 0);
            return;
        }

        Debug.Log($"Tipo de arma: isRanged={newWeaponDataHolder.isRanged}, isHitscan={newWeaponDataHolder.isHitscan}");

        if (newWeaponDataHolder.isRanged && newWeaponDataHolder.isHitscan)
        {
            playerMeeleAttack.enabled = false;
            PlayerRangedAttack.enabled = false;
            raycastWeapon.enabled = true;
            raycastWeapon.RangedhitscanUpdate(armaActual);
        }
        else if (newWeaponDataHolder.isRanged && !newWeaponDataHolder.isHitscan)
        {
            playerMeeleAttack.enabled = false;
            PlayerRangedAttack.enabled = true;
            raycastWeapon.enabled = false;
            PlayerRangedAttack.RangedWeaponUpdate(armaActual);
        }
        else
        {
            raycastWeapon.enabled = false;
            PlayerRangedAttack.enabled = false;
            playerMeeleAttack.enabled = true;
            playerMeeleAttack.MeeleWeaponUpdate(armaActual);
        }

        if (CurrentData == null)
            CurrentData = newWeaponDataHolder.data;

        SetWeaponAnimator(CurrentData != null ? CurrentData.weaponIndex : 0);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void WeaponUpdateServerRpc(int WeaponIndex, RpcParams rpcParams = default)
    {
        if (!IsServer)
        {
            UpdateWeaponLocal(WeaponIndex);
            return;
        }

        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        equippedWeaponIndex.Value = WeaponIndex;
        UpdateWeaponLocal(WeaponIndex);
        WeaponUpdateClientRpc(WeaponIndex);
    }

    [ClientRpc]
    private void WeaponUpdateClientRpc(int WeaponIndex)
    {
        UpdateWeaponLocal(WeaponIndex);
    }

    // =========================
    // ANIMATOR
    // =========================

    private void SetWeaponAnimator(int weaponIndex)
    {
        Debug.Log("intendo de cambio de animacion");
        WeaponSwapServerRpc(weaponIndex);
    }
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]

    private void WeaponSwapServerRpc(int weaponIndex)
    {
        WeaponSwapClientRpc(weaponIndex);

    }


    [ClientRpc]
    private void WeaponSwapClientRpc(int weaponIndex)
    {
        RuntimeAnimatorController controller = WeaponDatabase.GetWeaponDataByIndex(weaponIndex).animatorController;
        animator.runtimeAnimatorController = controller;
    }






}
