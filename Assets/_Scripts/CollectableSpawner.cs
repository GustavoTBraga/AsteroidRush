using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    public static CollectableSpawner Instance { get; private set; }

    [Header("Configuração")]
    public GameObject coleatavelPrefab;
    public int quantidadePorGrupo = 5;

    // Limites da tela (960x600)
    private float limiteX = 4.5f;
    private float limiteY = 2.5f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnarGrupo();
    }

    public void SpawnarGrupo()
    {
        GameController.DefinirGrupo(quantidadePorGrupo);

        for (int i = 0; i < quantidadePorGrupo; i++)
        {
            Vector2 posicao = PosicaoAleatoria();
            Instantiate(coleatavelPrefab, posicao, Quaternion.identity);
        }
    }

    Vector2 PosicaoAleatoria()
    {
        float x = Random.Range(-limiteX, limiteX);
        float y = Random.Range(-limiteY, limiteY);
        return new Vector2(x, y);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
