using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;


//public class DetectorCesto : MonoBehaviour
//{
//    public int pontuacao = 0;

//    // Lista para garantir que o mesmo objeto não pontue duas vezes seguidas
//    public List<GameObject> objetosProcessados = new List<GameObject>();

//    private void OnTriggerEnter(Collider other)
//    {
//        // Verifica se o objeto já passou por aqui antes
//        if (!objetosProcessados.Contains(other.gameObject))
//        {
//            pontuacao++;
//            objetosProcessados.Add(other.gameObject);

//            Debug.Log("Ponto computado! Pontuação total: " + pontuacao);

//            // Opcional: Remover o objeto da lista após X segundos 
//            // caso você queira permitir que a mesma bola pontue de novo depois
//            // StartCoroutine(LimparObjetoDaLista(other.gameObject));
//        }
//    }
//}



public class DetectorCesto : MonoBehaviour
{
    [Header("Configurações de Pontuação")]
    public int pontuacao = 0;
    public TextMeshProUGUI textoPlacar; // Arraste seu texto do Canvas para cá

    private List<GameObject> objetosProcessados = new List<GameObject>();

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se o objeto já pontuou
        if (!objetosProcessados.Contains(other.gameObject))
        {
            pontuacao++;
            objetosProcessados.Add(other.gameObject);

            AtualizarUI();
        }
    }

    void AtualizarUI()
    {
        if (textoPlacar != null)
        {
            textoPlacar.text = "Itens: " + pontuacao.ToString();
        }
    }
}