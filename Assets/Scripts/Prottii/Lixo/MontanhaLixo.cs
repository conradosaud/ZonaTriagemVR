using UnityEngine;

public class MontanhaLixo : MonoBehaviour
{
    public Transform pontoMax; //até onde as montanhas podem crescer
    public float itensPorcentagem; //compara os itens máximos que podem cair do cesto. Precisa ser %. Cada montanha tem um valor diferente para ficar mais dinâmico.
    float numItens; //quantos objetos precisam cair para a montanha crescer.
    float velocidade = 1; //velocidade do crescer. Adiocinar objeto vazio "ponto" (prefab) até onde a montanha vai subir.

    void Start()
    {
        numItens = CestoLixo.instancia.itens_maximos_chao * itensPorcentagem;
    }

    void Update()
    {
        VerificarCestoLixo();
    }

    void VerificarCestoLixo()
    {
        if (CestoLixo.instancia.itens_caidos_cesto >= CestoLixo.instancia.itens_maximos + numItens)
        {
            CrescerMontanha();
        }
    }

    void CrescerMontanha()
    {
        if (transform.position != pontoMax.position)
        {
            transform.position = Vector3.MoveTowards(transform.position, pontoMax.position, velocidade * Time.deltaTime);

        }

        else 
        {
            Destroy(this);
        }
    }
}
