using System.Collections;
using UnityEngine;

public class Lixo : MonoBehaviour
{
    public LixoSO lixoSO;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Destruir()
    {
        Destroy(gameObject);
    }
    IEnumerator EncolherParaDestruir()
    {
        Vector3 encolhimentoMax = transform.localScale * 0.01f;
        while (transform.localScale.sqrMagnitude > encolhimentoMax.sqrMagnitude)
        {
            Vector3 encolhimento = transform.localScale * Time.deltaTime;
            transform.localScale -= encolhimento;
            yield return null;
        }

        Destruir();
    }

    void InvocarCorrotina()
    {
        StartCoroutine(EncolherParaDestruir());
    }

    public void DestruirLixo(int tempoEspera)
    {
        Invoke("InvocarCorrotina", tempoEspera);
    }

    public void ArremessarLixo(float forca_arremeco)
    {
        float x = Random.Range(-10, 10.1f) * Time.deltaTime * 100;
        float y = Random.Range(1, 5.1f) * forca_arremeco * Time.deltaTime * 100; //O arremesso é usado exclusivamente no Y, pois o pulo vertical é o mais importante.
        float z = Random.Range(-10, 10.1f) * Time.deltaTime * 100;

        Vector3 impulso = new(x, y, z);

        rb.AddForce(impulso, ForceMode.Impulse);

        //InvocarDestruirLixo(tempoEspera); //Substituído pelo Script "DeletarLixo".
    }
}
