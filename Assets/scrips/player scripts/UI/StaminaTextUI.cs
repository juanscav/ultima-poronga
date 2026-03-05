using TMPro;
using Unity.Netcode;
using UnityEngine;

public class StaminaTextUI : MonoBehaviour
{
    private PlayerStats PlayerStats;
    public TMP_Text text;

    void Start()
    {
        // Obtener el player local
        if (NetworkManager.Singleton.LocalClient != null &&
            NetworkManager.Singleton.LocalClient.PlayerObject != null)
        {
            PlayerStats = NetworkManager.Singleton.LocalClient.PlayerObject
                .GetComponent<PlayerStats>();

            if (PlayerStats != null)
                Debug.Log("PlayerStats local asignado correctamente");
        }
    }

    void Update()
    {
        if (PlayerStats == null) return;


        text.text = PlayerStats.currentStamina.Value + " / " + PlayerStats.finalMaxStamina;
    }
}
