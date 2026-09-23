using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimentacaoLixeiras : MonoBehaviour
{
    public Transform posI;
    public Transform posF;
    public void AtivarMovimentoUnico(Transform proxPosicao, float velocidade)
    {
        StartCoroutine(MovimentoUnico(proxPosicao, velocidade));
    }
    public void AtivarMovimentoContinuo(Transform posInicial, Transform posFinal, float velocidade)
    {
        StartCoroutine(MovimentoContinuo(posInicial, posFinal, velocidade));
    }

    IEnumerator MovimentoUnico(Transform proxPosicao, float velocidade)
    {
        while (transform.position != proxPosicao.position)
        {
            transform.position = Vector3.MoveTowards(transform.position, proxPosicao.position, velocidade * Time.deltaTime);
            yield return null;
        }

        StopAllCoroutines();
    }

    IEnumerator MovimentoContinuo(Transform posInicial, Transform posFinal, float velocidade)
    {
        while (true)
        {
            posI = posInicial;
            posF = posFinal;
            Debug.Log("Entrou..");
            while (transform.position != posFinal.position)
            {
                transform.position = Vector3.MoveTowards(transform.position, posFinal.position, velocidade * Time.deltaTime);
                Debug.Log("Indo..");
                yield return null;
            }
            yield return null;

            while (transform.position != posInicial.position)
            {
                transform.position = Vector3.MoveTowards(transform.position, posInicial.position, velocidade * Time.deltaTime);
                Debug.Log("Voltando..");
                yield return null;
            }
            Debug.Log("Repetindo..");
            yield return null;
        }
    }
}
