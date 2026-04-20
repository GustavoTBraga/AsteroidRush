using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    AudioSource audio;
    public float speed;
    public AudioClip somDano;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveHorizontal, moveVertical);

        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);

        if (movement != Vector2.zero)
        {
            float angulo = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo - 90f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Coletavel")
        {
            audio.Play();
            TimerManager.Instance.ReiniciarTimer();

            bool grupoCompleto = GameController.Coletar();
            Destroy(other.gameObject);

            if (grupoCompleto)
            {
                CollectableSpawner.Instance.SpawnarGrupo();
            }
        }

        if (other.tag == "Asteroide")
        {
            if (somDano != null)
                audio.PlayOneShot(somDano);
        }
    }
}
