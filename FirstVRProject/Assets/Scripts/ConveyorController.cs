using UnityEngine;

public class ConveyorController : MonoBehaviour
{
    public bool ligada = true;

    public ConveyorBelt animacaoEsteira;
    public ConveyorMover movimentoEsteira;

    void Awake()
    {
        ResolverReferencias();
    }

    void Start()
    {
        ResolverReferencias();
        AplicarEstado();
    }

    void OnValidate()
    {
        ResolverReferencias();
    }

    void ResolverReferencias()
    {
        if (animacaoEsteira == null)
            animacaoEsteira = GetComponent<ConveyorBelt>();

        if (movimentoEsteira == null)
            movimentoEsteira = GetComponent<ConveyorMover>();
    }

    public void SetLigada(bool valor)
    {
        ResolverReferencias();
        ligada = valor;
        AplicarEstado();
    }

    public void ToggleLigada()
    {
        SetLigada(!ligada);
    }

    void AplicarEstado()
    {
        if (animacaoEsteira != null)
            animacaoEsteira.enabled = ligada;

        if (movimentoEsteira != null)
            movimentoEsteira.enabled = ligada;
    }
}