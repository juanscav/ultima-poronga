using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public TextMeshPro damageText;
    public float lifetime = 1f;
    public float moveSpeed = 1f;

    private float timer;
    private Camera mainCamera;
    private Vector3 startPosition;

    public void Setup(float damage, Transform enemyTransform)
    {
        Debug.Log($"DamagePopup Setup: damage={damage}, damageText={damageText}");
        if (damageText != null)
        {
            damageText.text = damage.ToString("F0");
            Debug.Log($"Texto asignado: {damageText.text}");
                  damageText.text = "";
            damageText.SetText(damage.ToString("F0"));
            damageText.fontSize = 5;
            damageText.color = Color.red;
            damageText.alignment = TextAlignmentOptions.Center;
            damageText.ForceMeshUpdate();
        }
        else
        {
            Debug.LogError("damageText es NULL en DamagePopup!");
        }
        mainCamera = Camera.main;
        startPosition = enemyTransform.position + Vector3.up * 2f + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.3f, 0.3f), Random.Range(-0.5f, 0.5f));
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position = startPosition + Vector3.up * moveSpeed * timer;
        timer += Time.deltaTime;
        
        if (damageText != null)
        {
            Color color = damageText.color;
            color.a = 1 - (timer / lifetime);
            damageText.color = color;
        }
        
        if (mainCamera != null)
            transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
    }
}
