using UnityEngine;

public class Lixeira : MonoBehaviour
{
    public LixoSO lixoSO;
    public int tempoEsperaDeletar = 10; //Quanto tempo para apagar o gameobject do lixo.

    void OnTriggerEnter(Collider item)
    {
        VerificarTipo(item.gameObject);
    }

    void VerificarTipo(GameObject lixo)
    {
        if (!lixo.GetComponent<Lixo>()) return;

        if (lixo.GetComponent<Lixo>().lixoSO == lixoSO)
        {
            lixo.transform.parent = transform;
            DeletarLixo(lixo);
            return;
        } 

        ExpulsarItem(lixo);
    }

    void OnTriggerStay(Collider item)
    {
        Rigidbody rb = item.gameObject.GetComponent<Rigidbody>();
        if (rb.linearVelocity.sqrMagnitude > 0.1 * Time.deltaTime) return;
        ExpulsarItem(item.gameObject);
    }

    void DeletarLixo(GameObject lixo)
    {
        lixo.GetComponent<Lixo>().DestruirLixo(tempoEsperaDeletar);
    }

    void ExpulsarItem(GameObject lixo)
    {
        if (lixo.GetComponent<Lixo>())
        {
            lixo.GetComponent<Lixo>().ArremessarLixo(CestoLixo.instancia.arremesso); //Chama a função de arremesso com a variável pública desse script. Usa a variável do Cesto para consistência.
            lixo.transform.parent = null;
        }
    }
}
