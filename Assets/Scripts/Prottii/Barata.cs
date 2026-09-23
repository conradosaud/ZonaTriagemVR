using UnityEngine;

public class Barata : MonoBehaviour
{
    public float velocidade;
    public float distancia;

    // Update is called once per frame
    void Update()
    {
        OlharJogador();

        if (Vector3.Distance(Camera.main.transform.position, transform.position) <= distancia)
        {
            VoarNaCara();
            return;
        }

        SeguirJogador();
    }
    void OlharJogador()
    {
        Quaternion olharPara = Quaternion.LookRotation(Camera.main.transform.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, olharPara, velocidade * Time.deltaTime);
    }

    void SeguirJogador()
    {
        transform.position = Vector3.MoveTowards(transform.position, Camera.main.transform.position, velocidade * Time.deltaTime);
    }

    void VoarNaCara()
    {
        Vector3 olharPara = Camera.main.transform.position + Camera.main.transform.forward * distancia;
        transform.position = Vector3.Lerp(transform.position, olharPara, Time.deltaTime * velocidade);
    }
}
