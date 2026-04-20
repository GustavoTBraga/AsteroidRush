using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Configuração")]
    public GameObject asteroidePrefab;
    public float intervaloSpawn = 2f;
    public float velocidadeMinima = 2f;
    public float velocidadeMaxima = 5f;

    // Limites da tela (para 960x600)
    private float limiteX = 5.5f;
    private float limiteY = 3.5f;

    private float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameController.gameOver) return;

        timer += Time.deltaTime;
        if (timer >= intervaloSpawn)
        {
            timer = 0f;
            SpawnarAsteroide();
        }
    }

    void SpawnarAsteroide()
    {
        int lado = Random.Range(0, 4);
        Vector2 posicaoSpawn;
        Vector2 direcao;

        switch (lado)
        {
            case 0: // cima
                posicaoSpawn = new Vector2(Random.Range(-limiteX, limiteX), limiteY + 1f);
                direcao = new Vector2(Random.Range(-1f, 1f), -1f);
                break;
            case 1: // baixo
                posicaoSpawn = new Vector2(Random.Range(-limiteX, limiteX), -limiteY - 1f);
                direcao = new Vector2(Random.Range(-1f, 1f), 1f);
                break;
            case 2: // esquerda
                posicaoSpawn = new Vector2(-limiteX - 1f, Random.Range(-limiteY, limiteY));
                direcao = new Vector2(1f, Random.Range(-1f, 1f));
                break;
            default: // direita
                posicaoSpawn = new Vector2(limiteX + 1f, Random.Range(-limiteY, limiteY));
                direcao = new Vector2(-1f, Random.Range(-1f, 1f));
                break;
        }

        // Cria o asteroide e define velocidade aleatória
        float vel = Random.Range(velocidadeMinima, velocidadeMaxima);
        GameObject novo = Instantiate(asteroidePrefab, posicaoSpawn, Quaternion.identity);
        novo.GetComponent<Asteroids>().Inicializar(direcao, vel);
    }
}
