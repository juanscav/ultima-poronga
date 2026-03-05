using System.Globalization;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

/*
    This file has a commented version with details about how each line works. 
    The commented version contains code that is easier and simpler to read. This file is minified.
*/

/// <summary>
/// Camera movement script for third person games.
/// This Script should not be applied to the camera! It is attached to an empty object and inside
/// it (as a child object) should be your game's MainCamera.
/// </summary>
public class CameraController : NetworkBehaviour
{
    private Transform player;
    public float rayDistance = 1000f;

    // Exposed aim info so other scripts can read where the camera is aiming
    public Vector3 mira;
    public Vector3 aimPoint;
    public Vector3 aimDirection;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // En el momento que spawnea en red, asumimos que el padre es el player
            player = transform.parent;

            // Extra: para depurar
            Debug.Log("Soy owner de la cámara 3. Mi player padre es: " + player.name);
        }
        else
        {
            // Si no soy owner, desactivo el script para no mover otra cámara
            gameObject.SetActive(false); // Esto desactiva la cámara en los jugadores que no son dueños
            return;
        }
    }

    [Tooltip("Enable zoom in/out when scrolling the mouse wheel. Does not work with joysticks.")]
    public bool canZoom = true;
    [Space]
    [Tooltip("The higher it is, the faster the camera moves. It is recommended to increase this value for games that uses joystick.")]
    public float sensitivity = 5f;

    [Tooltip("Camera Y rotation limits. The X axis is the maximum it can go up and the Y axis is the maximum it can go down.")]
    public Vector2 cameraLimit = new Vector2(-45, 40);

    private Vector3 baseOffset;
    private float currentDistance;
    private float currentX = 0f;
    private float currentY = 0f;
    public float zoomSpeed = 5f;
    public float minDistance = 2f;
    public float maxDistance = 10f;

    float mouseX;
    float mouseY;
    public float offsetDistanceY;
    public float offsetDistanceX;
    public float offsetDistanceZ;

    [Header("Configuración")]
    public float rotationSpeed = 5f;
    public float verticalSpeed = 2f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 80f;
    public bool clickToMoveCamera = false;

    private Vector3 targetPosition;
    public float positionSpeed = 5f;

    public Vector3 offset;// = new Vector3(0f, 2f, -5f); // Offset relativo al jugador

    void Start()
    {
        {
            // Calcular la distancia inicial
            Vector3 initialOffset = player.position;
            currentDistance = Mathf.Clamp(initialOffset.magnitude, minDistance, maxDistance);

            // Configurar el offset base con las variables públicas
            baseOffset = new Vector3(offsetDistanceX, offsetDistanceY, offsetDistanceZ);

            // Calcular los ángulos iniciales
            Vector3 flatOffset = new Vector3(initialOffset.x, 0, initialOffset.z);
            if (flatOffset != Vector3.zero)
            {
                currentX = Mathf.Atan2(flatOffset.x, flatOffset.z) * Mathf.Rad2Deg;
            }
            currentY = Mathf.Asin(initialOffset.y / currentDistance) * Mathf.Rad2Deg;

            if (!clickToMoveCamera)
            {
                UnityEngine.Cursor.lockState = CursorLockMode.Locked;
                UnityEngine.Cursor.visible = false;
            }
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Actualizar el offset en tiempo real por si cambia durante la ejecución
        baseOffset = new Vector3(offsetDistanceX, offsetDistanceY, offsetDistanceZ);

        // Manejar zoom con la rueda del ratón
        if (canZoom && Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            currentDistance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }

        // Manejar rotación con el ratón
        if (!clickToMoveCamera || (clickToMoveCamera && Input.GetMouseButton(0)))
        {
            currentX += Input.GetAxis("Mouse X") * rotationSpeed;
            currentY -= Input.GetAxis("Mouse Y") * verticalSpeed;
            currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);
        }

        // Calcular la posición de la cámara con el offset
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        // Aplicar el offset base (X, Y, Z) como desplazamiento local del jugador
        Vector3 offsetPosition = player.position + player.TransformDirection(baseOffset);

        // Calcular dirección de la cámara
        Vector3 direction = rotation * Vector3.back;

        // Calcular posición final con distancia constante
        Vector3 desiredPosition = offsetPosition + direction * currentDistance;

        // Aplicar posición y rotación
        transform.position = desiredPosition;

        // Hacer que la cámara mire al punto de offset
        transform.LookAt(offsetPosition);


        // --- Raycast hacia adelante de la cámara (petición del usuario) ---
        // Crear un rayo que sale desde la posición de la cámara hacia su dirección forward
        Ray ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * 30f);
        // Obtener todos los impactos hasta rayDistance y buscar el primero que NO sea parte del jugador
        RaycastHit[] hits = Physics.RaycastAll(ray, rayDistance);
        if (hits != null && hits.Length > 0)
        {
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            bool found = false;

            // Obtener índice de la layer "UI" (si existe). Si no existe, NameToLayer devuelve -1.
            int uiLayer = LayerMask.NameToLayer("UI");

            foreach (var h in hits)
            {
                if (h.collider == null) continue;

                // Ignorar colisiones con objetos en la layer "UI"
                if (uiLayer != -1 && h.collider.gameObject.layer == uiLayer) continue;

                // Ignorar colisiones con el propio jugador (cualquier collider que sea hijo de 'player')
                if (player != null && h.collider.transform.IsChildOf(player)) continue;

                // Impacto válido encontrado
                aimPoint = h.point;
                found = true;
                break;
            }

            if (!found)
            {
                // Si todos los impactos eran con el jugador o UI, fijamos el punto lejano
                aimPoint = ray.origin + ray.direction * rayDistance;
            }
        }
        else
        {
            // Si no colisiona, fijar el punto en la máxima distancia
            aimPoint = ray.origin + ray.direction * rayDistance;
        }

        // Guardar la dirección del rayo para lecturas externas
        aimDirection = ray.direction;
    }
}