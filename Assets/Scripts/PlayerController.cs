using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 3.0f; // velocidade do jogador
    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector2 ultimaDirecao = Vector2.right; // direcao em que o jogador esta olhando

    [Header("Vida")]
    public int vidaMaxima = 100;
    public int vida = 100;

    [Header("Arma")]
    public GameObject balaPrefab;
    public int municaoMaxima = 60;
    public int municao = 30;
    public float tempoEntreTiros = 0.25f;
    private float proximoTiro = 0f;
    private float tempoAnimacaoTiro = 0f;

    [Header("Animacao")]
    public AnimacaoSprite animCapitao; // sprites do Sobrevivente1
    public AnimacaoSprite animCapita;  // sprites do Sobrevivente2
    public bool spriteOlhaParaDireita = true;
    private AnimacaoSprite anim;
    private SpriteRenderer sr;

    private bool morto = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        vida = vidaMaxima;

        // personagem escolhido na tela inicial (0 = Capitao, 1 = Capita)
        int escolhido = PlayerPrefs.GetInt("personagem", 0);
        if (escolhido == 0)
        {
            anim = animCapitao;
        }
        else
        {
            anim = animCapita;
        }

        // se o outro personagem nao foi configurado usa o que existir
        if (anim == null)
        {
            anim = animCapitao;
        }
        if (anim == null)
        {
            anim = animCapita;
        }

        if (animCapitao != null) animCapitao.enabled = (anim == animCapitao);
        if (animCapita != null) animCapita.enabled = (anim == animCapita);

        if (GameManager.instance != null)
        {
            GameManager.instance.AtualizarHUD();
        }
    }

    void Update()
    {
        if (morto)
        {
            return;
        }

        // quando o jogo termina o jogador fica parado
        if (GameManager.instance != null && GameManager.instance.jogoTerminou)
        {
            movementDirection = Vector2.zero;
            return;
        }

        HandleMovement();
        Atirar();
        Animar();
    }

    void FixedUpdate()
    {
        if (morto)
        {
            return;
        }

        if (movementDirection != Vector2.zero)
        {
            rb.MovePosition(rb.position + movementDirection * speed * Time.fixedDeltaTime);
        }
    }

    void HandleMovement()
    {
        // "Horizontal" e "Vertical" ja funcionam com setas, WASD e joystick
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movementDirection = new Vector2(horizontal, vertical).normalized;

        if (movementDirection != Vector2.zero)
        {
            ultimaDirecao = movementDirection;
        }
    }

    void Atirar()
    {
        bool apertouTiro = Input.GetButton("Fire1") || Input.GetKey(KeyCode.Space);

        if (!apertouTiro || Time.time < proximoTiro)
        {
            return;
        }

        proximoTiro = Time.time + tempoEntreTiros;

        if (municao <= 0)
        {
            GameManager.instance.MostrarMensagem("Sem municao! Procure caixas de municao.", 1.5f);
            return;
        }

        // com o mouse atira na direcao do cursor, sem mouse atira para onde esta olhando
        Vector2 direcao = ultimaDirecao;
        if (Input.GetMouseButton(0))
        {
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouse.z = 0;
            direcao = (mouse - transform.position).normalized;
            ultimaDirecao = direcao;
        }

        municao--;
        tempoAnimacaoTiro = 0.2f;

        Vector3 posicaoTiro = transform.position + (Vector3)(direcao * 0.4f);
        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        GameObject bala = Instantiate(balaPrefab, posicaoTiro, Quaternion.Euler(0, 0, angulo));
        bala.GetComponent<Bala>().Disparar(direcao);

        GameManager.instance.AtualizarHUD();
    }

    void Animar()
    {
        // vira o sprite para esquerda ou direita
        if (ultimaDirecao.x != 0)
        {
            bool olhandoEsquerda = ultimaDirecao.x < 0;
            if (spriteOlhaParaDireita)
            {
                sr.flipX = olhandoEsquerda;
            }
            else
            {
                sr.flipX = !olhandoEsquerda;
            }
        }

        if (anim == null)
        {
            return;
        }

        tempoAnimacaoTiro -= Time.deltaTime;

        if (tempoAnimacaoTiro > 0)
        {
            anim.Tocar(anim.atacando, true);
        }
        else if (movementDirection != Vector2.zero)
        {
            anim.Tocar(anim.andando, true);
        }
        else
        {
            anim.Tocar(anim.parado, true);
        }
    }

    public void TomarDano(int dano)
    {
        if (morto)
        {
            return;
        }

        vida -= dano;

        // pisca em vermelho
        sr.color = Color.red;
        Invoke("VoltarCor", 0.1f);

        if (vida <= 0)
        {
            vida = 0;
            Morrer();
        }

        GameManager.instance.AtualizarHUD();
    }

    void VoltarCor()
    {
        sr.color = Color.white;
    }

    void Morrer()
    {
        morto = true;
        movementDirection = Vector2.zero;

        if (anim != null)
        {
            anim.Tocar(anim.morrendo, false);
        }

        // espera 1 segundo para dar tempo da animacao de morte antes da tela final
        Invoke("FimDeJogo", 1f);
    }

    void FimDeJogo()
    {
        // derrota: pontos de vida chegaram a zero
        GameManager.instance.Derrota("Seus pontos de vida chegaram a zero.");
    }

    public void Curar(int quantidade)
    {
        vida += quantidade;
        if (vida > vidaMaxima)
        {
            vida = vidaMaxima;
        }
        GameManager.instance.AtualizarHUD();
    }

    public void AdicionarMunicao(int quantidade)
    {
        municao += quantidade;
        if (municao > municaoMaxima)
        {
            municao = municaoMaxima;
        }
        GameManager.instance.AtualizarHUD();
    }
}
