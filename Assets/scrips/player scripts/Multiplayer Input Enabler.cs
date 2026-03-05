using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;



public class ClientPlayerMove :NetworkBehaviour
{
    [SerializeField] private Camera m_Camera1;
    [SerializeField] private Camera m_Camera3;
    [SerializeField] private ThirdPersonController m_thirdPersonController;

    private void Awake()
    {
        m_Camera1.enabled = false;
        m_Camera3.enabled = false;
        m_thirdPersonController.enabled = false;

    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            m_thirdPersonController.enabled = true;
            m_Camera1.enabled = true;
            m_Camera3.enabled = true;
        }

    }
    
   

}