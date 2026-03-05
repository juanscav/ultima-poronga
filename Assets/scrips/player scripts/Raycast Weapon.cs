using System.Globalization;
using Unity.Netcode;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.Image;

public class RaycastWeapon : NetworkBehaviour
{
    private GameObject currentWeapon;
    private WeaponAttack currentWeaponAttack;
    private PlayerShootNet currentPlayerShootNet;
    private WeaponDataHolder WeaponDataHolder;

    private Transform muzzle;
    public Camera cam;
    public Vector3 weaponmuzzle;
    public int bulletSpeed;
    public LayerMask aimMask;
    public Vector3 aimPoint;
    [SerializeField] private ThirdPersonController ThirdPersonController;
    private Animator animator;

    private float netDamage;
    private float netSpeed;
    private bool initialized = false;
    private float projectiles;
    private float spread;
    private float range = 50f;


    [Header("Debug")]
    public bool drawDebug = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = ThirdPersonController.ActiveCamera;
        animator = GetComponent<Animator>();
    }

    public void RangedhitscanUpdate(GameObject currentWeapon)
    {
        Debug.Log($"RangedhitscanUpdate llamado. IsOwner: {IsOwner}, IsServer: {IsServer}");
        // Guardar referencia local al arma actual
        this.currentWeapon = currentWeapon;

        // Intentar obtener el holder de datos del arma (si existe)
        WeaponDataHolder = currentWeapon.GetComponent<WeaponDataHolder>();

        // Obtener el componente WeaponMuzzle dentro de los hijos (si existe)
        muzzle = WeaponDataHolder.weaponMuzzle;
        if (muzzle != null)
        {
            weaponmuzzle = muzzle.position;

            Debug.Log($"Muzzle encontrado. Posición del cañón: {weaponmuzzle}");
        }
        else
        {
            Debug.LogWarning("WeaponMuzzle no encontrado en currentWeapon ni en sus hijos.");
        }

        // Si WeaponDataHolder expone daño/velocidad, asignarlos aquí. Ejemplo (descomentar si existen):
        if (WeaponDataHolder != null)
        {
            netDamage = WeaponDataHolder.data.damage;
            netSpeed = WeaponDataHolder.data.bulletSpeed;
            spread = WeaponDataHolder.data.bulletSpread;
            projectiles = WeaponDataHolder.data.proyectiles;

        }

        initialized = true; // ✅ YA está listo
        Debug.Log("inicializado");
    }


    // Update is called once per frame
    void Update()
    {
        if (!initialized) return;

        if (WeaponDataHolder == null) return;

        muzzle = WeaponDataHolder.weaponMuzzle;
        if (muzzle == null)
        {
            Debug.LogWarning("muzzle sigue siendo null después de leer WeaponDataHolder.weaponMuzzle.");
            return;
        }

        weaponmuzzle = muzzle.position;
        aimPoint = ThirdPersonController?.mira ?? Vector3.zero;

        if (Input.GetMouseButtonDown(0))
        {
            Disparar();
            animator.SetTrigger("atack");
        }
    }

    public void Disparar()
    {
        if (!IsOwner) return;// 🔒 solo el player local puede disparar

        Debug.Log("CLIENT: DISPARO ENVIADO AL client");

        // ThirdPersonController.mira debe ser un punto en mundo (raycast hit point).
        Vector3 aimPointWorld = ThirdPersonController.mira;

        // Asegúrate de que weaponmuzzle sea posición mundial; si es local, transforma:
        // Vector3 muzzleWorld = currentWeapon.transform.TransformPoint(weaponmuzzleLocal);
        Vector3 muzzleWorld = weaponmuzzle;

        ShootServerRpc(muzzleWorld, aimPointWorld);
    }



    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void ShootServerRpc(Vector3 muzzleworld, Vector3 aimpoint)
    {
        if (muzzleworld == null || aimpoint == null)
        {
            Debug.LogError("Falta asignar origin o target");
            return;
        }
        Debug.Log("raycast iniciado en server");
        Vector3 baseDirection = (aimpoint - muzzleworld).normalized;

        for (int i = 0; i < projectiles; i++)
        {
            // Genera dispersión en forma de cono
            Vector3 direction = (baseDirection + Random.insideUnitSphere * spread).normalized;

            if (Physics.Raycast(muzzleworld, direction, out RaycastHit hit, range))
            {
                if (drawDebug)
                    Debug.DrawRay(muzzleworld, direction * hit.distance, Color.red, 1f);

                Debug.Log("Impactó a: " + hit.collider.name);

                if (hit.collider.CompareTag("Enemy"))
                {
                    var enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
                    if (enemyHealth == null) continue; // si estás en un for

                    enemyHealth.TakeDamage(netDamage, OwnerClientId);
                    Debug.Log("Enemy hit for " + netDamage + " damage.");
                }
            }
            else
            {
                if (drawDebug)
                    Debug.DrawRay(muzzleworld, direction * 30f, Color.yellow, 1f);
            }
        }
    }










}
