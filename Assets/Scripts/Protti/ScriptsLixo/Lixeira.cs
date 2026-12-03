using UnityEngine;

namespace Protti
{
public class Lixeira : MonoBehaviour
{
    public LixoSO lixoSO;
    void Start()
    {
        
    }
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Lixo>().lixoSO == lixoSO)
        {
            Debug.Log("Lixo descartado: "+ lixoSO.tipo);
            Destroy(other.gameObject);
        }
    }
}
}
