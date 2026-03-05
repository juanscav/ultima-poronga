using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    public GameObject shopCanvas;
    private bool playerInRange = false;

    void Start()
    {
        if (shopCanvas != null)
            shopCanvas.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            shopCanvas.SetActive(!shopCanvas.activeSelf);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (shopCanvas != null)
                shopCanvas.SetActive(false);
        }
    }
}
