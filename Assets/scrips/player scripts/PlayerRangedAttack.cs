using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class PlayerRangedAttack : NetworkBehaviour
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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = ThirdPersonController.ActiveCamera;
        animator = GetComponent<Animator>();
    }

    public void RangedWeaponUpdate(GameObject currentWeapon)
    {
        Debug.Log("empezado el WeaponUpdate");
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

        Debug.Log("CLIENT: DISPARO ENVIADO AL SERVER");

        // ThirdPersonController.mira debe ser un punto en mundo (raycast hit point).
        Vector3 aimPointWorld = ThirdPersonController.mira;

        // Asegúrate de que weaponmuzzle sea posición mundial; si es local, transforma:
        // Vector3 muzzleWorld = currentWeapon.transform.TransformPoint(weaponmuzzleLocal);
        Vector3 muzzleWorld = weaponmuzzle;

        ShootServerRpc(muzzleWorld, aimPointWorld);
    }

    [Rpc(SendTo.Server)]
    void ShootServerRpc(Vector3 muzzleWorldPos, Vector3 aimPointWorld)
    {
        if (BulletPool.Instance == null)
        {
            Debug.LogError("BulletPool NULL");
            return;
        }

        // Dirección desde la boca hacia el punto de mira
        Vector3 direction = (aimPointWorld - muzzleWorldPos);
        if (direction.sqrMagnitude <= 0.0001f)
        {
            // Fallback: usar forward del jugador/arma para evitar LookRotation(0)
            direction = transform.forward;
        }
        direction = direction.normalized;

        Quaternion rot = Quaternion.LookRotation(direction);

        NetworkObject bulletNet = BulletPool.Instance.GetBullet(muzzleWorldPos, rot);

        float damage = netDamage;
        float speed = netSpeed;

        bulletNet.GetComponent<NetworkBullet>()
            .Fire(direction, GetComponent<Collider>(), damage, speed, OwnerClientId);
        Debug.Log("SERVER: DISPARO CREADO EN EL SERVER");
    } 

}
