using UnityEngine;

public class materialTypes : MonoBehaviour
{
    public enum TipoMaterial
    {
        Plastico,
        Papel,
        Vidro,
        Metal,
        Organico,
        Eletronico
    }

    [Header("Configurações do Item")]
    [Tooltip("Selecione o tipo de material para este modelo 3D")]
    public TipoMaterial material;


    public void Coletar()
    {
        Debug.Log("Você coletou um item do tipo: " + material);

        // Aqui você pode adicionar lógica de pontuação, ex:
        // if (material == TipoMaterial.Plastico) { Pontos += 10; }
    }
}
