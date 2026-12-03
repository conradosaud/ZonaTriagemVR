using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Protti
{
public class Cesto : MonoBehaviour
{
    public List<Transform> itens_caidos_cesto = new(); //Lista de itens que caem no cesto.
    public List<Transform> itens_caidos_chao = new(); //Lista de itens que caem no chão.
    public int itens_maximos = 10; //Quantidade máxima de itens que podem cair no cesto.
    public int itens_maximos_chao = 20; //Quantidade máxima de itens que podem cair no cesto.
    public float arremesso = 500; //Força do arremesso dos itens que caem após o cesto estar cheio. Apenas no eixo Y.


    //  --------------------> COLISÕES <-------------------- \\
    void OnTriggerEnter(Collider lixo) //Cesto não cheio
    {
        EncherCesto(lixo);
    }

    void OnCollisionEnter(Collision lixo) //Cesto cheio
    {
        ArremessarItens(lixo);
    }

    // ---------------------------------------------------- //
    

    void EncherCesto(Collider lixo) //Adiciona o item na lista de lixo
    {
        if (lixo.GetComponent<Lixo>() == true)
        {
            itens_caidos_cesto.Add(lixo.transform); //Adiciona o item na lista de itens caidos
            Destroy(lixo.gameObject); //Destroi o item após colidir com o Collider

            Debug.Log("Itens no cesto:" + itens_caidos_cesto.Count);

            VerificarPreenchimento(); //Verifica e evita o cesto de encher mais do que o limite
        }
    }

    void ArremessarItens(Collision lixo) //Arremessa o item usando o seu rigidbody
    {
        float x = Random.Range(-10, 10.1f) * Time.deltaTime * 100; 
        float y = Random.Range(1, 5.1f) * arremesso * Time.deltaTime * 100; //O arremesso é usado exclusivamente no Y, pois o pulo vertical é o mais importante.
        float z = Random.Range(-10, 10.1f) * Time.deltaTime * 100;

        Vector3 impulso = new(x, y, z);

        Rigidbody rb = lixo.gameObject.GetComponent<Rigidbody>();

        rb.AddForce(impulso, ForceMode.Impulse);

        itens_caidos_chao.Add(lixo.transform); //Adiciona os na lista os itens que cairam no chão.

        StartCoroutine(DestuirItem(lixo)); //Chama a função que destroi o item, baseado em tempo.
        StopCoroutine(DestuirItem(lixo));

        ContarItensChao(lixo.transform); //Chama a função que verifica se caíram muitos itens no chão.

        Debug.Log("Cesto cheio! Expulsando...");
    }

    void VerificarPreenchimento() //Verifica quando o cesto está cheio e ativa a mecânica do arremesso.
    {
        if (itens_caidos_cesto.Count >= itens_maximos)
        {
            Debug.Log("Cesto cheio!");

            GetComponent<BoxCollider>().isTrigger = false; //Desabilita a possibilidade do item ser excluído dentro do cesto, quando cheio.
        }
    }

    void ContarItensChao(Transform lixo) //Conta quantos itens cairam no chão e leva ao GameOver.
    {
        if(itens_caidos_chao.Count >= itens_maximos_chao)
        {
            Debug.Log("Avalixo!!!!!!!!!");
        }
    }

    IEnumerator DestuirItem(Collision lixo) //Destroi o item arremessado.
    {
        yield return new WaitForSeconds(5);
        Destroy(lixo.gameObject);
    }
}
}
