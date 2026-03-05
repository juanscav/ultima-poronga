using UnityEngine;
using Unity.Netcode;
using Unity.Mathematics;


public class PlayerShootNet : NetworkBehaviour
{
    private Camera cam;
    public Vector3 weaponmuzzle;
    public float bulletSpeed = 60f;
    public LayerMask aimMask;
    private ThirdPersonController thirdPersonController;
    private GameObject currentWeapon;
    private PlayerShootNet currentPlayerShootNet;
    private WeaponDataHolder WeaponDataHolder;
    private Transform muzzle;
    public Transform cañon;
    public Vector3 shootPoint;
    public Vector3 mira;
    private float netDamage;
    private float netSpeed;
    private bool initialized = false;


    void Start()
    {
        // Obtener el componente ThirdPersonController del mismo GameObject
        thirdPersonController = GetComponent<ThirdPersonController>();

        if (thirdPersonController == null)
        {
            Debug.LogError("ThirdPersonController no encontrado en este GameObject.");
            return;
        }
        // Obtener la c�mara activa desde el controlador si existe
        cam = thirdPersonController.ActiveCamera;
        if (cam == null)
        {
            Debug.LogWarning("C�mara para el arma no encontrada en ThirdPersonController.");
        }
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


    void Update()
    {
        if (cañon != null)
        {
            shootPoint = cañon.position;
        }

        if (currentPlayerShootNet != null)
        {
            weaponmuzzle = currentPlayerShootNet.shootPoint;
        }
    }


    public void Disparar(ThirdPersonController thirdPersonController)
    {
        Debug.Log("CLIENT: INTENTO DISPARAR");
        if (!IsOwner) return;
        Debug.Log("CLIENT: DISPARO ENVIADO AL SERVER");

        // ThirdPersonController.mira debe ser un punto en mundo (raycast hit point).
        Vector3 aimPointWorld = thirdPersonController.mira;

        // Aseg�rate de que weaponmuzzle sea posici�n mundial; si es local, transforma:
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

        // Direcci�n desde la boca hacia el punto de mira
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



