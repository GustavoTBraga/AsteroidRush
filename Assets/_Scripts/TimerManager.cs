using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance { get; private set; }

    [Header("Configuração")]
    public float tempoLimite = 5f;

    [Header("UI")]
    public TextMeshProUGUI textoTimer;
    public TextMeshProUGUI textoCronometro;

    private float tempoAtual;
    private float tempoTotal = 0f;
    private bool rodando = false;

    public float TempoAtual => tempoAtual;
    public float TempoTotal => tempoTotal;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (textoTimer != null)
            textoTimer.gameObject.SetActive(false);
    }

    void Start()
    {
        IniciarTimer();
    }

    public void IniciarTimer()
    {
        tempoAtual = tempoLimite;
        tempoTotal = 0f;
        rodando = true;
        if (textoTimer != null)
            textoTimer.gameObject.SetActive(true);
        if (textoCronometro != null)
            textoCronometro.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!rodando) return;

        tempoAtual -= Time.deltaTime;
        tempoTotal += Time.deltaTime;
        tempoAtual = Mathf.Max(tempoAtual, 0f);

        AtualizarUI();

        if (tempoAtual <= 0f)
        {
            rodando = false;
            if (textoTimer != null)
                textoTimer.gameObject.SetActive(false);
            GameController.TriggerTimeOver();
        }
    }

    public void ReiniciarTimer()
    {
        tempoAtual = tempoLimite;
    }

    public void PararTimer()
    {
        rodando = false;
        if (textoTimer != null)
            textoTimer.gameObject.SetActive(false);
        if (textoCronometro != null)
            textoCronometro.gameObject.SetActive(false);
    }

    void AtualizarUI()
    {
        if (textoTimer != null)
        {
            textoTimer.text = tempoAtual.ToString("F1") + "s";
            if (tempoAtual > 3f)
                textoTimer.color = Color.white;
            else if (tempoAtual > 1.5f)
                textoTimer.color = new Color(1f, 0.6f, 0f);
            else
                textoTimer.color = Color.red;

            float pulso = tempoAtual <= 2f ? 1f + Mathf.Sin(Time.time * 10f) * 0.08f : 1f;
            textoTimer.transform.localScale = new Vector3(pulso, pulso, 1f);
        }

        if (textoCronometro != null)
        {
            int minutos = Mathf.FloorToInt(tempoTotal / 60f);
            int segundos = Mathf.FloorToInt(tempoTotal % 60f);
            textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    public string GetTempoFormatado()
    {
        int minutos = Mathf.FloorToInt(tempoTotal / 60f);
        int segundos = Mathf.FloorToInt(tempoTotal % 60f);
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}
