using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Coloque este script no CanvasHUD.
/// Cria uma mira simples no centro da tela.
/// </summary>
public class Crosshair : MonoBehaviour
{
    [Header("Aparência")]
    public Color corNormal = Color.white;
    public Color corSobreAlvo = Color.yellow;
    public float tamanho = 20f;

    private Image mira;
    private Camera camPrincipal;

    void Start()
    {
        camPrincipal = Camera.main;

        // Cria a mira por código — não precisa criar nada na UI manualmente
        GameObject obj = new GameObject("Mira");
        obj.transform.SetParent(transform, false);

        mira = obj.AddComponent<Image>();
        mira.color = corNormal;

        // Textura de ponto simples
        mira.sprite = CriarSpritePonto();

        RectTransform rt = mira.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot     = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(tamanho, tamanho);
    }

    void Update()
    {
        if (mira == null || camPrincipal == null) return;

        Ray ray = new Ray(camPrincipal.transform.position, camPrincipal.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, 30f))
        {
            // Muda de cor se tiver olhando pra algo com TeleportPoint ou GazeButton
            bool sobreInterativo =
                hit.transform.GetComponent<TeleportPoint>() != null ||
                hit.transform.GetComponentInParent<TeleportPoint>() != null ||
                hit.transform.GetComponent<GazeButton>() != null ||
                hit.transform.GetComponentInParent<GazeButton>() != null;

            mira.color = sobreInterativo ? corSobreAlvo : corNormal;
        }
        else
        {
            mira.color = corNormal;
        }
    }

    private Sprite CriarSpritePonto()
    {
        int res = 64;
        Texture2D tex = new Texture2D(res, res);
        Vector2 centro = new Vector2(res / 2f, res / 2f);
        float raio = res / 2f;

        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), centro);
                float alpha = dist < raio ? 1f : 0f;
                tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }
}
