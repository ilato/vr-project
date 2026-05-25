using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Gerencia o round completo: timer, pontuação, UI e classificação final.
/// Coloque este script num GameObject vazio chamado "RoundManager".
/// </summary>
public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance { get; private set; }

    [Header("Configurações do Round")]
    [Tooltip("Duração do round em segundos")]
    public float duracaoRound = 60f;

    [Header("Referências UI")]
    [Tooltip("Painel inicial com a mensagem de boas-vindas")]
    public GameObject painelInicial;

    [Tooltip("Painel que aparece DURANTE o round (timer + contador)")]
    public GameObject painelHUD;

    [Tooltip("Painel final com classificação")]
    public GameObject painelFinal;

    [Tooltip("Texto do timer no HUD (ex: '0:60')")]
    public TextMeshProUGUI textoTimer;

    [Tooltip("Texto do contador de presentes no HUD")]
    public TextMeshProUGUI textoContador;

    [Tooltip("Texto da classificação no painel final")]
    public TextMeshProUGUI textoClassificacao;

    [Tooltip("Texto da mensagem final (ex: 'O natal foi salvo!')")]
    public TextMeshProUGUI textoMensagemFinal;

    [Tooltip("Texto da pontuação final (ex: 'Você entregou 12 presentes!')")]
    public TextMeshProUGUI textoPontuacaoFinal;

    [Header("Referências de Gameplay")]
    [Tooltip("Script da esteira para pausar ao fim do round")]
    public MonoBehaviour[] scriptsDaEsteira; // arraste os ConveyorController aqui

    // --- Estado interno ---
    private int pontuacao = 0;
    private float tempoRestante;
    private bool roundAtivo = false;

    void Awake()
    {
        // Singleton simples
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        MostrarPainelInicial();
    }

    void Update()
    {
        if (!roundAtivo) return;

        tempoRestante -= Time.deltaTime;

        // Atualiza o timer na tela
        if (textoTimer != null)
        {
            int segundos = Mathf.CeilToInt(Mathf.Max(tempoRestante, 0f));
            textoTimer.text = "⏱ " + segundos + "s";

            // Deixa vermelho nos últimos 10 segundos
            textoTimer.color = segundos <= 10 ? Color.red : Color.white;
        }

        if (tempoRestante <= 0f)
        {
            EncerrarRound();
        }
    }

    // -------------------------------------------------------
    // CHAMADO PELO BOTÃO DE SPAWN (ou pelo seu SpawnScript)
    // -------------------------------------------------------
    public void IniciarRound()
    {
        pontuacao = 0;
        tempoRestante = duracaoRound;
        roundAtivo = true;

        AtualizarContador();

        // Liga esteiras
        SetEsteiras(true);

        // Troca painéis
        if (painelInicial != null) painelInicial.SetActive(false);
        if (painelFinal != null)   painelFinal.SetActive(false);
        if (painelHUD != null)     painelHUD.SetActive(true);

        Debug.Log("Round iniciado!");
    }

    // -------------------------------------------------------
    // CHAMADO PELO SleighTrigger quando um presente chega
    // -------------------------------------------------------
    public void AdicionarPonto()
    {
        if (!roundAtivo) return;

        pontuacao++;
        AtualizarContador();
        Debug.Log("Presente entregue! Total: " + pontuacao);
    }

    // -------------------------------------------------------
    // FIM DO ROUND
    // -------------------------------------------------------
    private void EncerrarRound()
    {
        roundAtivo = false;
        SetEsteiras(false);

        if (painelHUD != null) painelHUD.SetActive(false);
        if (painelFinal != null) painelFinal.SetActive(true);

        // Pontuação
        if (textoPontuacaoFinal != null)
            textoPontuacaoFinal.text = "Você entregou " + pontuacao + " presentes!";

        // Classificação
        string emoji, titulo, mensagem;

        if (pontuacao >= 10)
        {
            emoji    = "🥇";
            titulo   = "ÓTIMO!";
            mensagem = "O Natal foi salvo! Papai Noel agradece!";
        }
        else if (pontuacao >= 5)
        {
            emoji    = "🥈";
            titulo   = "MÉDIO";
            mensagem = "Algumas crianças ficarão sem presentes...";
        }
        else
        {
            emoji    = "🥉";
            titulo   = "RUIM";
            mensagem = "O Natal fracassou! 😢";
        }

        if (textoClassificacao != null)
            textoClassificacao.text = emoji + " " + titulo;

        if (textoMensagemFinal != null)
            textoMensagemFinal.text = mensagem;

        Debug.Log("Round encerrado! Pontuação: " + pontuacao + " | " + titulo);
    }

    // -------------------------------------------------------
    // HELPERS
    // -------------------------------------------------------
    private void MostrarPainelInicial()
    {
        if (painelInicial != null) painelInicial.SetActive(true);
        if (painelHUD != null)     painelHUD.SetActive(false);
        if (painelFinal != null)   painelFinal.SetActive(false);
    }

    private void AtualizarContador()
    {
        if (textoContador != null)
            textoContador.text = "🎁 " + pontuacao;
    }

    private void SetEsteiras(bool ligado)
    {
        foreach (var script in scriptsDaEsteira)
        {
            if (script != null) script.enabled = ligado;
        }
    }

    // -------------------------------------------------------
    // Chamado por um botão UI de "Jogar Novamente"
    // -------------------------------------------------------
    public void Reiniciar()
    {
        MostrarPainelInicial();
    }
}
