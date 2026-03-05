using TMPro;
using Unity.Netcode;
using UnityEngine;

public class statsUI : MonoBehaviour
{
    private PlayerStats PlayerStats;
    public TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

    // Update is called once per frame
    void Update()
    {
          if (PlayerStats == null || text == null) return;

        text.text = $"Damage: {PlayerStats.finalDamageMultiplier}\n" +
                        $"Attack Speed: {PlayerStats.finalAtackSpeedMultiplier}\n" +
                        $"Movement Speed: {PlayerStats.finalMovementSpeedMultiplier}\n" +
                        $"Max Health: {PlayerStats.finalMaxHeatlhMultiplier}\n" +
                        $"Stamina: {PlayerStats.finalStaminaMultiplier}";
        
    }
}
