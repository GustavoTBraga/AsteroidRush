using UnityEngine;

public class Asteroids : MonoBehaviour
{
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Inicializar(Vector2 dir, float vel)
    {
        rb.linearVelocity = dir.normalized * vel;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(transform.position.x) > 15f ||
            Mathf.Abs(transform.position.y) > 15f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameController.PerderVida();
            Destroy(gameObject);
        }
    }
}
