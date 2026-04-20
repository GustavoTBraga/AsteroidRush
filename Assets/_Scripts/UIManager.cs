using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject endGamePanel;
    public TextMeshProUGUI textoTempoFinal;
    public TextMeshProUGUI textoColetaveis;

    private bool painelMostrado = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (textoColetaveis != null)
            textoColetaveis.text = "Estrelas: " + GameController.TotalColetados;

        if (GameController.gameOver && !painelMostrado)
        {
            painelMostrado = true;
            TimerManager.Instance?.PararTimer();

            if (textoColetaveis != null)
                textoColetaveis.gameObject.SetActive(false);

            endGamePanel.SetActive(true);

            if (textoTempoFinal != null && TimerManager.Instance != null)
                textoTempoFinal.text = "Tempo: " + TimerManager.Instance.GetTempoFormatado();
        }
    }
}
