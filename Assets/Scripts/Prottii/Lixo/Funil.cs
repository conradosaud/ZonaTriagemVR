using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Funil : MonoBehaviour
{
    public List<Transform> lixo;
    public Transform pontoSpawn;
    public float tempoSpawn = 3;
    void Start()
    {
        StartCoroutine(SpawnItens());
    }

    IEnumerator SpawnItens()
    {
        while (true)
        {
            yield return new WaitForSeconds(tempoSpawn);
            Transform instanciado = Instantiate(lixo[Random.Range(0, lixo.Count)]);
            instanciado.position = pontoSpawn.position;
        }
    }
}
