using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PlayerStats : NetworkBehaviour
{
    public static PlayerStats Instance;

    public float basedamageMultiplier;
    public float baseAtackSpeedMultiplier;
    public float baseMovementSpeedMultiplier;
    public float baseMaxheathMultiplier;
    public float baseMaxstaminaMultiplier;

    public float finalDamageMultiplier;
    public float finalAtackSpeedMultiplier;
    public float finalMovementSpeedMultiplier;
    public float finalMaxHeatlhMultiplier;
    public float finalStaminaMultiplier;

    public NetworkVariable<float> currentHealth = new NetworkVariable<float>();
    public float finalMaxHealth;

    public NetworkVariable<int> currentStamina = new NetworkVariable<int>();
    public int finalMaxStamina;
    public float regenRate = 2;
    public float regenDelay = 2;

    public GameObject inventoryCanvas;

    private Coroutine regenCoroutine;

    // Acumulador en punto flotante para preservar fracciones de regeneraci�n
    private float staminaFloat;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        basedamageMultiplier = 100 ;
        baseAtackSpeedMultiplier = 100;
        baseMovementSpeedMultiplier = 100;
        baseMaxheathMultiplier = 100;
        baseMaxstaminaMultiplier = 100;
        
        currentHealth.Value = finalMaxHealth;
        currentStamina.Value = finalMaxStamina;
        staminaFloat = currentStamina.Value;

        if (inventoryCanvas != null)
            inventoryCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && inventoryCanvas != null)
            inventoryCanvas.SetActive(!inventoryCanvas.activeSelf);

        if (Input.GetKeyDown(KeyCode.H))
            PlayerInventory.Instance.AddItem(0);

    }

    public void ApplyItemBonuses(float damageBonus, float speedBonus, float healthBonus)
    {
        finalDamageMultiplier = basedamageMultiplier + damageBonus;
        finalMovementSpeedMultiplier = baseMovementSpeedMultiplier + speedBonus;
        finalMaxHeatlhMultiplier = baseMaxheathMultiplier + healthBonus;
        finalMaxHealth = finalMaxHeatlhMultiplier;

        Debug.Log($"Stats actualizados - Damage: {finalDamageMultiplier}, Speed: {finalMovementSpeedMultiplier}, Health: {finalMaxHealth}");
    }

    public void updateStats()
    {
       // finalDamageMultiplier;
    }

    public void TakeDamage(float dmg)
    {
        if (!IsServer) return;

        currentHealth.Value -= dmg;
        currentHealth.Value = Mathf.Clamp(currentHealth.Value, 0, finalMaxHealth);
    }

    public void UseStamina(int amount)
    {
        if (!IsServer) return;
        currentStamina.Value -= amount;
        currentStamina.Value = Mathf.Clamp(currentStamina.Value, 0, finalMaxStamina);

        // Mantener el acumulador sincronizado con el valor entero actual
        staminaFloat = currentStamina.Value;

        if (regenCoroutine != null)
            StopCoroutine(regenCoroutine);

        regenCoroutine = StartCoroutine(RegenRoutine());
    }


    IEnumerator RegenRoutine()
    {
            // esperar regenDelay segundos
        yield return new WaitForSeconds(regenDelay);

        // regenerar mientras no est� lleno
        while (currentStamina.Value < finalMaxStamina)
        {
            // sumar en el acumulador float para no perder fracciones peque�as
            staminaFloat += regenRate * Time.deltaTime;

            // convertir a int redondeando al entero m�s cercano al asignar
            currentStamina.Value = Mathf.Clamp(Mathf.RoundToInt(staminaFloat), 0, finalMaxStamina);

            yield return null;
        }

        regenCoroutine = null;
    }
}

