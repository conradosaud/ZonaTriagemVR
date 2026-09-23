using System.Collections;
using UnityEngine;

public class Rato : MonoBehaviour
{
    public float velocidade;
    public float forcaPulo;

    bool estaPulando = false;
    void Update()
    {
        OlharJogador();
        SeguirJogador();
        PularNoJogador();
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

    void PularNoJogador()
    {
        if (estaPulando) return;
        if (Vector3.Distance(Camera.main.transform.position, transform.position) < 3)
        {
            StartCoroutine(Pular());
            return;
        }
        
    }

    IEnumerator Pular()
    {
        estaPulando = true;
        while (estaPulando)
        {
            Vector3 impulso = new Vector3(0, 1, 0) * forcaPulo * 100 * Time.deltaTime;
            Rigidbody rb = GetComponent<Rigidbody>();

            rb.AddForce(impulso, ForceMode.Impulse);

            if(Vector3.Distance(Camera.main.transform.position, transform.position) > 3) estaPulando = false;

            yield return new WaitForSeconds(5);
        }
        StopCoroutine(Pular());
    }
}
