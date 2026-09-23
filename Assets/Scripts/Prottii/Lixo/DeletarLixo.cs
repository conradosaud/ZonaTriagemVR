using UnityEngine;

public class DeletarLixo : MonoBehaviour
{
    public int tempoParaDestruir = 20; //Tempo para o Lixo ser destruído.
    /*
        Esse script é usado unicamente para chamar a função de deletar os itens.
        Usar em objetos que não queremos deixar o lixo acumulando (Chão e parede do cenário).
        É mais otimizado se uma única superfície fique verificando colisão do que cada um dos objetos invocados.
    */

    void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.CompareTag("Lixo")) //Todos os Lixos invocados precisam ter a Tag "Lixo".
        {
            collision.gameObject.GetComponent<Lixo>().DestruirLixo(tempoParaDestruir);
        }
    }
}
