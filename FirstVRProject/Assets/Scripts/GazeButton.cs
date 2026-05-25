using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
 
public class GazeButton : MonoBehaviour
{
    [Header("Configuração")]
    public float tempoParaAtivar = 2f;
 
    [Tooltip("Marca se quiser que o botão suma após ativar (ex: botão Começar)")]
    public bool desativarAposUsar = false;
 
    public UnityEvent aoAtivar;
 
    [Header("Feedback Visual (opcional)")]
    public Image imagemProgresso;
    public Color corNormal = Color.white;
    public Color corSelecionado = Color.yellow;
 
    private float tempoOlhando = 0f;
    private bool ativado = false;
    private Camera camPrincipal;
    private Image imagemBotao;
 
    void Start()
    {
        camPrincipal = Camera.main;
        imagemBotao = GetComponent<Image>();
        if (imagemProgresso != null)
            imagemProgresso.fillAmount = 0f;
    }
 
    void Update()
    {
        if (ativado) return;
 
        bool olhandoParaMim = EstaOlhando();
 
        if (olhandoParaMim)
        {
            tempoOlhando += Time.deltaTime;
            if (imagemBotao != null) imagemBotao.color = corSelecionado;
            if (imagemProgresso != null) imagemProgresso.fillAmount = tempoOlhando / tempoParaAtivar;
 
            if (tempoOlhando >= tempoParaAtivar)
                Ativar();
        }
        else
        {
            tempoOlhando = 0f;
            if (imagemBotao != null) imagemBotao.color = corNormal;
            if (imagemProgresso != null) imagemProgresso.fillAmount = 0f;
        }
    }
 
    private bool EstaOlhando()
    {
        if (camPrincipal == null) return false;
        Ray ray = new Ray(camPrincipal.transform.position, camPrincipal.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 50f))
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        return false;
    }
 
    private void Ativar()
    {
        aoAtivar.Invoke();
        Debug.Log("GazeButton ativado: " + gameObject.name);
 
        if (desativarAposUsar)
        {
            ativado = true;
            gameObject.SetActive(false);
        }
        else
        {
            // Reseta pra poder usar de novo (ex: botão de spawn)
            tempoOlhando = 0f;
            if (imagemProgresso != null) imagemProgresso.fillAmount = 0f;
        }
    }
}