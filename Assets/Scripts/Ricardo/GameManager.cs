using UnityEngine;
using TMPro; // Necessário para usar textos na Unity 6
using UnityEngine.SceneManagement; // Para reiniciar a fase

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI textoTimer; // Arraste o texto do relógio aqui
    public float tempoDeJogo = 120f; // Tempo total em segundos (Ex: 120 = 2 min)
    private bool jogoAcabou = false;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tempoDeJogo -= Time.deltaTime;

        if (textoTimer != null)
        {
            float minutos = Mathf.FloorToInt(tempoDeJogo / 60);
            float segundos = Mathf.FloorToInt(tempoDeJogo % 60);
            textoTimer.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }
}
