using UnityEngine;

[ExecuteAlways]
public class ConveyorBelt : MonoBehaviour
{
    public enum EixoComprimento
    {
        X,
        Z
    }

    public enum EixoTextura
    {
        X,
        Y
    }

    [Header("Animacao")]
    public float speed = 0.5f;
    public EixoTextura eixoOffset = EixoTextura.Y;

    [Header("Padronizacao da Textura")]
    public bool ajustaTilingAutomatico = true;
    public EixoComprimento eixoComprimento = EixoComprimento.Z;
    public EixoTextura eixoTiling = EixoTextura.Y;
    public float escalaBaseComprimento = 1f;
    public float tilingBase = 1f;

    [Header("Renderer da Correia")]
    public Renderer rendererCorreia;
    public string nomePreferidoRenderer = "PaletArrow";

    private MaterialPropertyBlock propertyBlock;
    private Vector2 tilingOriginal = Vector2.one;
    private Vector2 offsetOriginal = Vector2.zero;
    private bool configurado = false;

    void OnEnable()
    {
        Configurar();
    }

    void Start()
    {
        Configurar();
    }

    void OnValidate()
    {
        Configurar();
        AplicarVisual(Application.isPlaying ? Time.time * speed : 0f);
    }

    void Update()
    {
        if (rendererCorreia == null)
            Configurar();

        if (rendererCorreia == null)
            return;

        float offsetAnimado = Application.isPlaying ? Time.time * speed : 0f;
        AplicarVisual(offsetAnimado);
    }

    void Configurar()
    {
        if (rendererCorreia == null)
            rendererCorreia = EncontrarRendererDaCorreia();

        if (rendererCorreia == null)
        {
            configurado = false;
            return;
        }

        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        Material matBase = rendererCorreia.sharedMaterial;

        if (matBase != null && matBase.HasProperty("_BaseMap"))
        {
            tilingOriginal = matBase.GetTextureScale("_BaseMap");
            offsetOriginal = matBase.GetTextureOffset("_BaseMap");

            if (tilingOriginal == Vector2.zero)
                tilingOriginal = Vector2.one;
        }
        else
        {
            tilingOriginal = Vector2.one;
            offsetOriginal = Vector2.zero;
        }

        configurado = true;
    }

    Renderer EncontrarRendererDaCorreia()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in renderers)
        {
            if (r.name.ToLower().Contains(nomePreferidoRenderer.ToLower()))
                return r;
        }

        if (renderers.Length > 0)
            return renderers[0];

        return null;
    }

    void AplicarVisual(float offsetAnimado)
    {
        if (!configurado || rendererCorreia == null)
            return;

        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        Vector2 novoTiling = tilingOriginal;
        Vector2 novoOffset = offsetOriginal;

        if (ajustaTilingAutomatico)
        {
            float comprimentoAtual = 1f;

            if (eixoComprimento == EixoComprimento.X)
                comprimentoAtual = Mathf.Abs(transform.localScale.x);
            else
                comprimentoAtual = Mathf.Abs(transform.localScale.z);

            float fatorComprimento = comprimentoAtual / Mathf.Max(Mathf.Abs(escalaBaseComprimento), 0.0001f);

            if (eixoTiling == EixoTextura.X)
                novoTiling.x = tilingBase * fatorComprimento;
            else
                novoTiling.y = tilingBase * fatorComprimento;
        }

        if (eixoOffset == EixoTextura.X)
            novoOffset.x += offsetAnimado;
        else
            novoOffset.y += offsetAnimado;

        rendererCorreia.GetPropertyBlock(propertyBlock);
        propertyBlock.SetVector("_BaseMap_ST", new Vector4(novoTiling.x, novoTiling.y, novoOffset.x, novoOffset.y));
        rendererCorreia.SetPropertyBlock(propertyBlock);
    }
}