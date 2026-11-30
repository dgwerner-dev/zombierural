using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Bala : MonoBehaviour
{
    public float velocidade = 12f;
    public int dano = 1;
    public float tempoDeVida = 2f;

    private Vector2 direcao;

    void Awake()
    {
        // a bala nao sofre gravidade e so detecta o contato (trigger)
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    void Start()
    {
        Destroy(gameObject, tempoDeVida);
    }

    public void Disparar(Vector2 novaDirecao)
    {
        direcao = novaDirecao.normalized;
    }

    void Update()
    {
        transform.Translate(direcao * velocidade * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Zumbi zumbi = other.GetComponent<Zumbi>();
        if (zumbi != null)
        {
            zumbi.TomarDano(dano);
            Destroy(gameObject);
            return;
        }

        // bate em paredes e obstaculos (ignora o jogador e triggers)
        if (!other.isTrigger && !other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
