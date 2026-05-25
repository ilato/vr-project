using UnityEngine;

/// <summary>
/// Coloque este script no CanvasUI.
/// IMPORTANTE: rotação do CanvasUI deve estar em 0, 0, 0.
/// </summary>
public class BillboardCanvas : MonoBehaviour
{
    void LateUpdate()
    {
        // Copia a rotação da câmera e gira 180 no Y pra frente ficar de frente
        transform.rotation = Camera.main.transform.rotation * Quaternion.Euler(180, 0, 0);
    }
}
