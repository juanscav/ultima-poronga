using UnityEngine;

public class ToggleHUD : MonoBehaviour
{
    public CanvasGroup targetCanvasGroup; // El CanvasGroup que queremos controlar

    private bool isVisible = true; // Estado inicial, asumimos que empieza visible

    // Este método lo llamaremos desde el botón
    public void Toggle()
    {
        isVisible = !isVisible;

        targetCanvasGroup.alpha = isVisible ? 1 : 0;
        targetCanvasGroup.interactable = isVisible;
        targetCanvasGroup.blocksRaycasts = isVisible;
    }
}
