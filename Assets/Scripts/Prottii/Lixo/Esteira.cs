using UnityEngine;

public class Esteira : MonoBehaviour
{
    public float velocidade = 5;
    public Transform fimEsteira; //até onde o objeto anda para cair da esteira
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Lixo") || collision.gameObject.CompareTag("Player"))
        {
            MoverObjeto(collision.gameObject.transform);
        }
    }

    void MoverObjeto(Transform posicao)
    {
        posicao.position = Vector3.MoveTowards(posicao.position, fimEsteira.position, velocidade * Time.deltaTime);
    }
}
