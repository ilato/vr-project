using System.Collections;
using UnityEngine;

/// <summary>
/// Coloque este script em cada ponto azul de teleporte.
/// Cada ponto precisa de um Collider com Is Trigger marcado.
/// </summary>
public class TeleportPoint : MonoBehaviour
{
    [Header("Configuração")]
    [Tooltip("Tempo olhando para teleportar (segundos)")]
    public float tempoParaTeleportar = 1.5f;

    [Tooltip("O Player com CharacterController")]
    public CharacterController player;

    [Header("Feedback Visual")]
    [Tooltip("Objeto que escala pra mostrar progresso (opcional)")]
    public Transform indicadorProgresso;

    [Tooltip("Cor normal do indicador")]
    public Color corNormal = new Color(0f, 0.5f, 1f, 0.6f);

    [Tooltip("Cor ao ser olhado")]
    public Color corAtivo = new Color(1f, 1f, 0f, 0.9f);

    // --- Estado interno ---
    private float tempoOlhando = 0f;
    private bool teleportando = false;
    private Camera camPrincipal;
    private Renderer indicadorRenderer;
    private Vector3 escalaOriginal;

    void Start()
    {
        camPrincipal = Camera.main;

        if (indicadorProgresso != null)
        {
            escalaOriginal = indicadorProgresso.localScale;
            indicadorRenderer = indicadorProgresso.GetComponent<Renderer>();
            if (indicadorRenderer != null)
                indicadorRenderer.material.color = corNormal;
        }

        // Tenta achar o player automaticamente se não foi atribuído
        if (player == null)
            player = FindObjectOfType<CharacterController>();
    }

    void Update()
    {
        if (teleportando) return;

        bool olhando = EstaOlhando();

        if (olhando)
        {
            tempoOlhando += Time.deltaTime;
            float progresso = tempoOlhando / tempoParaTeleportar;

            // Feedback visual — escala cresce
            if (indicadorProgresso != null)
            {
                indicadorProgresso.localScale = escalaOriginal * (1f + progresso * 0.5f);
                if (indicadorRenderer != null)
                    indicadorRenderer.material.color = Color.Lerp(corNormal, corAtivo, progresso);
            }

            if (tempoOlhando >= tempoParaTeleportar)
                StartCoroutine(Teleportar());
        }
        else
        {
            // Reseta
            tempoOlhando = 0f;
            if (indicadorProgresso != null)
            {
                indicadorProgresso.localScale = escalaOriginal;
                if (indicadorRenderer != null)
                    indicadorRenderer.material.color = corNormal;
            }
        }
    }

    private bool EstaOlhando()
    {
        if (camPrincipal == null) return false;

        Ray ray = new Ray(camPrincipal.transform.position, camPrincipal.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 30f))
            return hit.transform == transform || hit.transform.IsChildOf(transform);

        return false;
    }

    private IEnumerator Teleportar()
    {
        teleportando = true;

        // Desativa o CharacterController pra mover sem conflito
        player.enabled = false;
        player.transform.position = transform.position;
        player.enabled = true;

        Debug.Log("Teleportou para: " + gameObject.name);

        // Pequena pausa antes de poder teleportar de novo
        yield return new WaitForSeconds(0.5f);

        tempoOlhando = 0f;
        teleportando = false;

        if (indicadorProgresso != null)
        {
            indicadorProgresso.localScale = escalaOriginal;
            if (indicadorRenderer != null)
                indicadorRenderer.material.color = corNormal;
        }
    }
}
