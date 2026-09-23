using UnityEngine;

public class CestoLixo : MonoBehaviour
{
    public int itens_caidos_cesto; //Quantia de itens que caem no cesto.
    public int itens_maximos = 10; //Quantidade máxima de itens que podem cair no cesto.
    public int itens_maximos_chao = 10; //Quantidade máxima de itens que podem cair no chão.

    public float arremesso = 10; //Força do arremesso dos itens que caem após o cesto estar cheio. Apenas no eixo Y.

    public static CestoLixo instancia;

    void Awake()
    {
        if(instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }

        else
        {
            Destroy(this);
        }
    }

    void OnTriggerEnter(Collider item) 
    {
        ContarLixo(item.gameObject); //Todo item que entra no Cesto adiciona na lista.
    }

    void OnTriggerStay(Collider item)
    {
        Rigidbody rb = item.gameObject.GetComponent<Rigidbody>();
        if (rb.linearVelocity.sqrMagnitude > 0.1 * Time.deltaTime) return;  //Se o item está se movendo, o código não roda.
        ExpulsarItem(item.gameObject); //Os itens que ficam na boca do Cesto serão arremessados, pois o Cesto está cheio.
    }

    void ContarLixo(GameObject lixo)
    {
        if (lixo.GetComponent<Lixo>())
        {
            itens_caidos_cesto++; //Faz a contagem na lista. Usado apenas no script da Montanha.
        }
    }

    void ExpulsarItem(GameObject lixo)
    {
        if (lixo.GetComponent<Lixo>())
        {
            lixo.GetComponent<Lixo>().ArremessarLixo(arremesso); //Chama a função de arremesso com a variável pública desse script.
        }
    }

    //void DestruirItem(Transform lixo) //Substituído pelo Script "DeletarLixo".
    //{
    //    lixo.gameObject.GetComponent<Lixo>().InvocarDestruirLixo(tempoDestruirLixo);
    //    Debug.Log("Itens na lista:" + itens_caidos_cesto);
    //}
}
