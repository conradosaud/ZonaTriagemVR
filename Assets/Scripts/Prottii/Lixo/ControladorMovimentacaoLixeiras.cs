using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControladorMovimentacaoLixeiras : MonoBehaviour
{
    public List<GameObject> lixeiras = new();
    public List<Transform> posicoesPadrao = new();
    public List<Transform> posicoesVerticais = new();
    public List<Transform> posicoesHorizontais = new();

    List<Transform> posicoesAtuais = new();
    List<Transform> posicoesAnteriores = new();
    List<Transform> proxPosicoes = new();

    public float velocidade = 5;

    private void Start()
    {
        posicoesAtuais = posicoesPadrao;
    }
    void MovimentoVertical()
    {
        proxPosicoes = posicoesVerticais;

        AtivarMovimentoContinuo();

        GravarPosicoes();
    }

    void MovimentoHorizontal()
    {
        proxPosicoes = posicoesHorizontais;

        AtivarMovimentoContinuo();

        GravarPosicoes();
    }

    void GravarPosicoes()
    {
        posicoesAnteriores = posicoesAtuais;
        posicoesAtuais = proxPosicoes;
    }

    void AtivarMovimentoContinuo()
    {
        for (int i = 0; i < lixeiras.Count; i++)
        {
            lixeiras[i].GetComponent<MovimentacaoLixeiras>().AtivarMovimentoContinuo(posicoesAtuais[i], proxPosicoes[i], velocidade * Time.deltaTime * Random.Range(0.5f, 2f));
        }
    }

    void AtivarMovimento() //Lixeiras andam até o novo local.
    {
        for (int i = 0; i < posicoesPadrao.Count; i++)
        {
            lixeiras[i].GetComponent<MovimentacaoLixeiras>().AtivarMovimentoUnico(proxPosicoes[i], velocidade * Time.deltaTime);
        }
    }

    void MudarPosicao() //Lixeiras teleportam até o local.
    {
        for (int i = 0; i < posicoesPadrao.Count; i++)
        {
            lixeiras[i].transform.position = proxPosicoes[i].transform.position;
        }

    }
    void EmbaralharPosicoes() //Funciona como uma fila. A primeira lixeira ganha a posição da segunda, a segunda da terceira etc.
    {
        for (int i = 0; i < posicoesAtuais.Count - 1; i++)
        {
            proxPosicoes.Add(posicoesAtuais[i + 1]);
        }
        proxPosicoes.Add(posicoesPadrao[0]);

        GravarPosicoes();
    }

}
