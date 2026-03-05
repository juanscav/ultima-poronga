using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
using Unity.Netcode;
using System.Collections;
using UnityEngine.ProBuilder.MeshOperations;
using Unity.Netcode.Components;

/*
    This file has a commented version with details about how each line works. 
    The commented version contains code that is easier and simpler to read. This file is minified.
*/


/// <summary>
/// Main script for third-person movement of the character in the game.
/// Make sure that the object that will receive this script (the player) 
/// has the Player tag and the Character Controller component.
/// </summary>
public class ThirdPersonController : NetworkBehaviour
{

    [Tooltip("Speed ​​at which the character moves. It is not affected by gravity or jumping.")]
    public float velocity = 5f;
    [Tooltip("This value is added to the speed value while the character is sprinting.")]
    public float sprintAdittion = 3.5f;
    [Tooltip("The higher the value, the higher the character will jump.")]
    public float jumpForce = 10f;
    [Tooltip("Stay in the air. The higher the value, the longer the character floats before falling.")]
    public float jumpTime = 0f;

    public KeyCode interact = KeyCode.E;

    float jumpDuration = 0.5f;
    float gravity = -50f; // velocidad terminal
    float gravityLerpTime = 0f; // tiempo que lleva cayendo




    [Space]
    [Tooltip("Force that pulls the player down. Changing this value causes all movement, jumping and falling to be changed as well.")]
    float jumpElapsedTime = 0;
    public GameObject characterrender;
    public GameObject characterrender2;
    public Camera Camera1;
    public Camera Camera3;
    public Camera ActiveCamera;
    private Canvas playerCanvas;
    private  CameraController ActiveCameraController;



    // Player states
    bool isJumping = false;
    bool isSprinting = false;
    bool isCrouching = false;
    bool ismoving = false;
    bool isthirdperson = true;
    bool isGrounded = true;


    // Inputs
    float inputHorizontal;
    float inputVertical;
    bool inputJump;
    bool inputCrouch;
    bool inputSprint;
    bool inputCameraChange;
    bool inputUseMouse;
    bool inputAtack;


    float directionX;
    float directionZ;
    float directionY;

    Animator animator;
    public NetworkAnimator networkAnimator;
    private CharacterController cc;
    public Vector3 mira;


    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }
        else { Debug.Log("SOY OWNER DEL PERSONAJE"); }
    }


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerCanvas = GameObject.FindGameObjectWithTag("main Menu").GetComponent<Canvas>();

        // Ocultar


        // Buscar el Canvas dentro del personaje

        // Ocultar Canvas (sin desactivarlo)
        playerCanvas.enabled = false;


        cc = GetComponent<CharacterController>();
        

        animator = GetComponent<Animator>();

        // Message informing the user that they forgot to add an animator
        if (animator == null)
            Debug.LogWarning("Hey buddy, you don't have the Animator component in your player. Without it, the animations won't work.");
        CameraChange();
    }


    // Update is only being used here to identify keys and trigger animations
    void Update()
    {

        // Input checkers

        inputUseMouse = Input.GetKeyDown(KeyCode.F1);
        inputCameraChange = Input.GetKeyDown(KeyCode.P);
        inputHorizontal = Input.GetAxis("Horizontal");
        inputVertical = Input.GetAxis("Vertical");
        inputJump = Input.GetButtonDown("Jump");
        inputSprint = Input.GetAxis("Fire3") == 1f;
        // Unfortunately GetAxis does not work with GetKeyDown, so inputs must be taken individually
        inputCrouch = Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.JoystickButton1);

        // Check if you pressed the crouch input key and change the player's state
        if (inputCrouch)
            isCrouching = !isCrouching;

        if (cc.velocity.magnitude > 0)
        {
            ismoving = true;
        }

        // Cambio de Camara

        if (inputCameraChange)
        {
            CameraChange();
        }

        if (inputUseMouse)
        {
            if (Cursor.lockState == CursorLockMode.Locked && Cursor.visible == false)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                // Canvas
                playerCanvas.enabled = true;


            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                // Ocultar
                // Ocultar Canvas (sin desactivarlo)
                playerCanvas.enabled = false;


            }


        }



        // Sprinting velocity boost or crounching desacelerate
        float velocityAdittion = 0;
        if (isSprinting)
            velocityAdittion = sprintAdittion;
        if (isCrouching)
            velocityAdittion = -(velocity * 0.50f); // -50% velocity

        // Direction movement
        directionX = inputHorizontal * (velocity + velocityAdittion) * Time.deltaTime;
        directionZ = inputVertical * (velocity + velocityAdittion) * Time.deltaTime;
        directionY = 0;

        if (!cc.isGrounded)
        {
            isGrounded = false;
        }
        else
        {
            isGrounded = true;
        }



        // Run and Crouch animation
        // If dont have animator component, this block wont run
        if (cc.isGrounded && animator != null)
        {
            animator.SetFloat("Horizontal Movement", inputHorizontal);
            animator.SetFloat("Vertical Movement", inputVertical);
             // Handle can jump or not
        
            if (inputJump && cc.isGrounded)
        {
            isJumping = true;
            animator.SetTrigger("Jump");
            animator.SetBool("Air", true);
            gravityLerpTime = 0f; // resetea la caída

        }


        }
        
        // Jump handler
        if (isJumping)
        {   jumpTime += Time.deltaTime;
            float currentForce = Mathf.Lerp(jumpForce, 0, jumpTime / jumpDuration);
            directionY = currentForce;

            if (jumpTime >= jumpDuration)
            {
                isJumping = false;
                jumpTime = 0f;
            }
        }

        else if (!cc.isGrounded)
        {
            animator.SetBool("Air", true);
            animator.SetBool("ground", false);


            // Add gravity to Y axis
            gravityLerpTime += Time.deltaTime;

            // Acelera la caída con una curva de lerp exponencial
            directionY = Mathf.Lerp(directionY, gravity, gravityLerpTime / 1.5f);

        }

        else
        {
            isJumping = false;
            animator.SetBool("ground", true);
            animator.SetBool("Air", false);
            directionY = directionY - 1f;
            gravityLerpTime = 0f; // resetea la caída

        }
        HeadHittingDetect();

    }

    // With the inputs and animations defined, FixedUpdate is responsible for applying movements and actions to the player
    private void LateUpdate()
    {
        // --- Character rotation --- 
        Vector3 camForward = ActiveCamera.transform.forward;
        Vector3 camRight = ActiveCamera.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 forward = camForward * directionZ;
        Vector3 right = camRight * directionX;

        if (isthirdperson) //                                ESTE CODIGO SIRVE PARA TERCERA PERSONA SIN MOVIMIENTO CAMBIAR DESPUES
        {
            Vector3 inputDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));

            if (inputDirection.magnitude > 0.01f)
            {
                camForward = ActiveCamera.transform.forward;
                camForward.y = 0;
                camForward.Normalize();

                Quaternion targetRotation = Quaternion.LookRotation(camForward);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.15f);
            }


        }
        else
        {
            if (camForward != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(camForward);
            }

        }




        // --- Movimiento ---
        Vector3 verticalDirection = Vector3.up * directionY * Time.deltaTime;
        Vector3 horizontalDirection = (transform.forward * directionZ) + (transform.right * directionX);

        Vector3 movement = verticalDirection + horizontalDirection;
        cc.Move(movement);

        mira = ActiveCameraController.aimPoint;

    }


    //This function makes the character end his jump if he hits his head on something
    void HeadHittingDetect()
    {
        float headHitDistance = 1.1f;
        Vector3 ccCenter = transform.TransformPoint(cc.center);
        float hitCalc = cc.height / 2f * headHitDistance;

        // Uncomment this line to see the Ray drawed in your characters head
        // Debug.DrawRay(ccCenter, Vector3.up * headHeight, Color.red);

        if (Physics.Raycast(ccCenter, Vector3.up, hitCalc))
        {
            jumpElapsedTime = 0;
            isJumping = false;
        }
    }
    void CameraChange()
    {
        if (!isthirdperson)
        {
            isthirdperson = true;
            ActiveCamera = Camera1;
            if (ActiveCamera != null)
                ActiveCameraController = ActiveCamera.GetComponent<CameraController>();

            Camera1.gameObject.SetActive(true);   // Activar cámara de 1ra persona
            Camera3.gameObject.SetActive(false);  // Desactivar cámara de 3ra persona



            characterrender.SetActive(false);  // se oculta en tercera persona
            characterrender2.SetActive(false);

            Debug.LogWarning("primera persona");
        }


        else
        {
            isthirdperson = false;

            
            ActiveCamera = Camera3;
            ActiveCameraController = ActiveCamera.GetComponent<CameraController>();
            Camera1.gameObject.SetActive(false);  // Desactivar cámara de 1ra persona
            Camera3.gameObject.SetActive(true);   // Activar cámara de 3ra persona



            characterrender.SetActive(true);  // se muestra en primera persona
            characterrender2.SetActive(true);

            Debug.LogWarning("tercera persona");
        }

    }

    private void OnDrawGizmos()
    {
        // Evitar excepciones si la clase no ha inicializado nada (aunque `mira` es Vector3)
        // Colores y radio configurables aquí (valores por defecto)
        Color previousColor = Gizmos.color;
        Gizmos.color = new Color(1f, 0.65f, 0f, 1f); // naranja (visible en la escena)
        float radius = 0.25f;

        // Dibuja una esfera de gizmo alrededor del punto 'mira'
        Gizmos.DrawWireSphere(mira, radius);

        // Restaurar color para no interferir con otros gizmos
        Gizmos.color = previousColor;
    }
}