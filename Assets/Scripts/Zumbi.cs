using UnityEngine;

public enum TipoZumbi
{
    Andarilho,
    Turista,
    Trabalhador
}

[RequireComponent(typeof(CircleCollider2D))]
public class Zumbi : MonoBehaviour
{
    public TipoZumbi tipo;
    public GameObject sangue; // efeito de sangue (opcional)

    // valores de cada tipo (definidos em ConfigurarTipo)
    private int vida;
    private float velocidade;
    private int dano;
    private float distanciaVisao;
    private int pontos;
    private bool surgeDeBeco = false;

    private float distanciaAtaque = 0.5f;
    private float intervaloAtaque = 1f;
    private float distanciaSurgir = 3.5f;
    private float proximoAtaque = 0f;
    private bool escondido = false;
    private bool morto = false;

    private Transform jogador;
    private SpriteRenderer sr;
    private AnimacaoSprite anim;

    public int Pontos
    {
        get { return pontos; }
    }

    // o Reset roda quando o script e adicionado no Editor: escolhe o tipo pelo nome do objeto
    void Reset()
    {
        if (name.StartsWith("Zombie2"))
        {
            tipo = TipoZumbi.Turista;
        }
        else if (name.StartsWith("Zombie3"))
        {
            tipo = TipoZumbi.Trabalhador;
        }
        else
        {
            tipo = TipoZumbi.Andarilho;
        }
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<AnimacaoSprite>();

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.25f;

        ConfigurarTipo();
    }

    void Start()
    {
        GameObject obj = GameObject.FindWithTag("Player");
        if (obj != null)
        {
            jogador = obj.transform;
        }

        // o turista surge de um beco: fica invisivel ate o jogador chegar perto
        if (surgeDeBeco)
        {
            escondido = true;
            sr.enabled = false;
            GetComponent<CircleCollider2D>().enabled = false;
        }
    }

    void ConfigurarTipo()
    {
        if (tipo == TipoZumbi.Andarilho)
        {
            // lento, pouca vida, ameaca baixa
            vida = 3;
            velocidade = 0.8f;
            dano = 5;
            distanciaVisao = 4f;
            pontos = 10;
        }
        else if (tipo == TipoZumbi.Turista)
        {
            // agil, vida media, ameaca media
            vida = 5;
            velocidade = 2.2f;
            dano = 8;
            distanciaVisao = 5f;
            pontos = 20;
            surgeDeBeco = true;
        }
        else
        {
            // resistente, precisa de mais tiros, ameaca alta
            vida = 12;
            velocidade = 1.2f;
            dano = 15;
            distanciaVisao = 4f;
            pontos = 40;
        }
    }

    // chamado quando a horda final e liberada: todos correm atras do jogador
    public void Acordar()
    {
        distanciaVisao = 999f;
        surgeDeBeco = false;
    }

    void Update()
    {
        if (morto || jogador == null)
        {
            return;
        }

        if (GameManager.instance != null && GameManager.instance.jogoTerminou)
        {
            return;
        }

        float distancia = Vector2.Distance(transform.position, jogador.position);

        if (escondido)
        {
            if (distancia > distanciaSurgir)
            {
                return;
            }
            Surgir();
        }

        if (distancia > distanciaVisao)
        {
            if (anim != null) anim.Tocar(anim.parado, true);
            return;
        }

        // vira para o lado do jogador
        sr.flipX = jogador.position.x < transform.position.x;

        if (distancia > distanciaAtaque)
        {
            transform.position = Vector2.MoveTowards(transform.position, jogador.position, velocidade * Time.deltaTime);
            if (anim != null) anim.Tocar(anim.andando, true);
        }
        else
        {
            if (anim != null) anim.Tocar(anim.atacando, true);
            Atacar();
        }
    }

    void Surgir()
    {
        escondido = false;
        sr.enabled = true;
        GetComponent<CircleCollider2D>().enabled = true;
    }

    void Atacar()
    {
        if (Time.time < proximoAtaque)
        {
            return;
        }

        proximoAtaque = Time.time + intervaloAtaque;
        jogador.GetComponent<PlayerController>().TomarDano(dano);
    }

    public void TomarDano(int danoRecebido)
    {
        if (morto)
        {
            return;
        }

        vida -= danoRecebido;

        // pisca em vermelho
        sr.color = Color.red;
        Invoke("VoltarCor", 0.1f);

        if (vida <= 0)
        {
            Morrer();
        }
    }

    void VoltarCor()
    {
        sr.color = Color.white;
    }

    void Morrer()
    {
        morto = true;
        GetComponent<CircleCollider2D>().enabled = false;

        if (sangue != null)
        {
            Instantiate(sangue, transform.position, Quaternion.identity);
        }

        GameManager.instance.ZumbiMorreu(this);

        if (anim != null && anim.morrendo.Length > 0)
        {
            anim.Tocar(anim.morrendo, false);
            Destroy(gameObject, 1.5f);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
