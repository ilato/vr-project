using UnityEngine;

/// <summary>
/// Coloque este script no GameObject do trenó (ou num filho com Box Collider).
/// O Collider PRECISA estar marcado como "Is Trigger".
/// Os presentes precisam ter a Tag "Present" (crie essa tag no Unity).
/// </summary>
public class SleighTrigger : MonoBehaviour
{
    [Tooltip("Tag dos objetos que são presentes (crie a tag 'Present' no Unity)")]
    public string tagPresente = "Present";

    [Tooltip("Efeito de partícula ao receber presente (opcional)")]
    public ParticleSystem efeitoEntrega;

    [Tooltip("Som ao receber presente (opcional)")]
    public AudioSource somEntrega;

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se o objeto que entrou é um presente
        if (!other.CompareTag(tagPresente)) return;

        // Toca efeitos visuais/sonoros
        if (efeitoEntrega != null) efeitoEntrega.Play();
        if (somEntrega != null)    somEntrega.Play();

        // Avisa o RoundManager para somar ponto
        if (RoundManager.Instance != null)
            RoundManager.Instance.AdicionarPonto();
        else
            Debug.LogWarning("SleighTrigger: RoundManager não encontrado na cena!");

        // Destroi o presente
        Destroy(other.gameObject);

        Debug.Log("Presente entregue ao trenó: " + other.gameObject.name);
    }
}
