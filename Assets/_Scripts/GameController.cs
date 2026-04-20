using UnityEngine;

public static class GameController
{
    private static bool timeOver;
    private static int vidas;
    private static int coletaveisRestantes;
    private static int totalColetados;

    public static int Vidas => vidas;
    public static int TotalColetados => totalColetados;

    public static bool gameOver
    {
        get { return timeOver || vidas <= 0; }
    }

    public static void Init()
    {
        timeOver = false;
        vidas = 3;
        coletaveisRestantes = 0;
        totalColetados = 0;
    }

    public static void TriggerTimeOver()
    {
        timeOver = true;
    }

    public static void PerderVida()
    {
        vidas--;
    }

    public static void DefinirGrupo(int quantidade)
    {
        coletaveisRestantes = quantidade;
    }

    public static bool Coletar()
    {
        totalColetados++;
        coletaveisRestantes--;
        return coletaveisRestantes <= 0;
    }
}
