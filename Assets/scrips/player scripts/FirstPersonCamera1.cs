using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;



public class First : NetworkBehaviour
{
    public float sensitivity = 2f;
    private float verticalRotation = 0f;
    public float verticalLimit = 90f;
    public Vector3 camForward { get; private set; }

    float xRotation = 0f;

    private Transform playerRoot;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // En el momento que spawnea en red, asumimos que el padre es el player
            playerRoot = transform.parent;

            // Extra: para depurar
            Debug.Log("Soy owner de la cámara 1. Mi player padre es: " + playerRoot.name);
        }
        else
        {
            // Si no soy owner, desactivo el script para no mover otra cámara
            gameObject.SetActive(false); // Esto desactiva la cámara en los jugadores que no son dueños
            return;

        }
    }

    void Start()
    {
        if (!IsOwner)
            gameObject.SetActive(false);
            return;


    }

    void Update()
    {
        if (!IsOwner || playerRoot == null) return;

        float mouseX = Input.GetAxisRaw("Mouse X") * sensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalLimit, verticalLimit);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotar el player root localmente
        playerRoot.Rotate(Vector3.up * mouseX);

        camForward = transform.forward;
    }
}

