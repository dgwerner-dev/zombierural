using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("HUD")]
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicao;
    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI textoTempo;
    public TextMeshProUGUI textoObjetivo;
    public TextMeshProUGUI textoMensagem;

    [Header("Tela final")]
    public GameObject painelFinal;
    public TextMeshProUGUI textoResultado;
    public TextMeshProUGUI textoMotivo;
    public TextMeshProUGUI textoPontuacaoFinal;

    [Header("Fase")]
    public PlayerController jogador;
    public GameObject hordaFinal;     // objeto pai de todos os zumbis da horda (comeca desativado)
    public Helicoptero helicoptero;
    public float tempoTotal = 300f;   // tempo em segundos para vencer a fase

    [Header("Pontuacao")]
    public int bonusVitoria = 500;
    public int bonusPorSegundoRestante = 2;
    public int bonusPorVidaRestante = 3;

    [HideInInspector] public int pontos = 0;
    [HideInInspector] public bool jogoTerminou = false;

    private float tempoRestante;
    private int hordaRestante = 0;
    private bool hordaIniciada = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        tempoRestante = tempoTotal;

        if (jogador == null)
        {
            jogador = FindFirstObjectByType<PlayerController>();
        }

        if (painelFinal != null)
        {
            painelFinal.SetActive(false);
        }

        // conta os zumbis da horda e esconde ate o jogador chegar no abrigo
        if (hordaFinal != null)
        {
            hordaRestante = hordaFinal.GetComponentsInChildren<Zumbi>(true).Length;
            hordaFinal.SetActive(false);
        }

        Escrever(textoObjetivo, "Objetivo: chegue ao abrigo nas montanhas");
        Escrever(textoMensagem, "");
        AtualizarHUD();
    }

    void Update()
    {
        if (jogoTerminou)
        {
            return;
        }

        // temporizador regressivo
        tempoRestante -= Time.deltaTime;
        if (tempoRestante <= 0)
        {
            tempoRestante = 0;
            Derrota("O tempo acabou!");
        }

        AtualizarHUD();
    }

    public void AtualizarHUD()
    {
        if (jogador != null)
        {
            Escrever(textoVida, "Vida: " + jogador.vida + "/" + jogador.vidaMaxima);
            Escrever(textoMunicao, "Municao: " + jogador.municao + "/" + jogador.municaoMaxima);
        }

        Escrever(textoPontos, "Pontos: " + pontos);

        int minutos = (int)tempoRestante / 60;
        int segundos = (int)tempoRestante % 60;
        Escrever(textoTempo, "Tempo: " + minutos.ToString("00") + ":" + segundos.ToString("00"));
    }

    void Escrever(TextMeshProUGUI texto, string conteudo)
    {
        if (texto != null)
        {
            texto.text = conteudo;
        }
    }

    public void MostrarMensagem(string mensagem, float duracao)
    {
        Escrever(textoMensagem, mensagem);
        CancelInvoke("LimparMensagem");
        Invoke("LimparMensagem", duracao);
    }

    void LimparMensagem()
    {
        Escrever(textoMensagem, "");
    }

    public void AdicionarPontos(int valor)
    {
        pontos += valor;
        AtualizarHUD();
    }

    public void ZumbiMorreu(Zumbi zumbi)
    {
        AdicionarPontos(zumbi.Pontos);

        // verifica se era um zumbi da horda final
        if (hordaIniciada && hordaFinal != null && zumbi.transform.IsChildOf(hordaFinal.transform))
        {
            hordaRestante--;
            Escrever(textoObjetivo, "Objetivo: elimine a horda (" + hordaRestante + " restantes)");

            if (hordaRestante <= 0)
            {
                LiberarHelicoptero();
            }
        }
    }

    public void IniciarHorda()
    {
        if (hordaIniciada)
        {
            return;
        }
        hordaIniciada = true;

        if (hordaFinal != null)
        {
            hordaFinal.SetActive(true);
            foreach (Zumbi z in hordaFinal.GetComponentsInChildren<Zumbi>())
            {
                z.Acordar();
            }
        }

        Escrever(textoObjetivo, "Objetivo: elimine a horda (" + hordaRestante + " restantes)");
        MostrarMensagem("A horda final chegou!", 3f);

        // se nao existir horda configurada o helicoptero ja e liberado
        if (hordaRestante <= 0)
        {
            LiberarHelicoptero();
        }
    }

    void LiberarHelicoptero()
    {
        if (helicoptero != null)
        {
            helicoptero.Liberar();
        }
        Escrever(textoObjetivo, "Objetivo: entre no helicoptero!");
        MostrarMensagem("Horda eliminada! Corra para o helicoptero!", 4f);
    }

    public void Vitoria()
    {
        if (jogoTerminou)
        {
            return;
        }

        // bonus por vencer, pelo tempo que sobrou e pela vida restante
        int bonus = bonusVitoria;
        bonus += (int)tempoRestante * bonusPorSegundoRestante;
        bonus += jogador.vida * bonusPorVidaRestante;
        pontos += bonus;

        FinalizarJogo("VITORIA!", "Voce escapou no helicoptero.");
    }

    public void Derrota(string motivo)
    {
        if (jogoTerminou)
        {
            return;
        }

        FinalizarJogo("DERROTA", motivo);
    }

    void FinalizarJogo(string resultado, string motivo)
    {
        jogoTerminou = true;
        Time.timeScale = 0f;

        Escrever(textoResultado, resultado);
        Escrever(textoMotivo, motivo);
        Escrever(textoPontuacaoFinal, "Pontuacao final: " + pontos);

        if (painelFinal != null)
        {
            painelFinal.SetActive(true);
        }
    }

    // botoes da tela final
    public void JogarNovamente()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VoltarAoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuInicial");
    }
}
