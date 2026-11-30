using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuInicial : MonoBehaviour
{
    public TextMeshProUGUI textoPersonagem;
    public TextMeshProUGUI textoInstrucoes;
    public string nomeDaFase = "MainScene";

    void Start()
    {
        Time.timeScale = 1f;

        textoInstrucoes.text =
            "OBJETIVO\n" +
            "Atravesse a zona rural da Chapada Diamantina ate o abrigo nas montanhas, " +
            "elimine a horda final e entre no helicoptero antes que o tempo acabe.\n\n" +
            "CONTROLES\n" +
            "Mover: setas, WASD ou joystick\n" +
            "Atirar: botao esquerdo do mouse (mira no cursor), Espaco ou Ctrl/botao do joystick (atira para onde voce olha)\n\n" +
            "PONTUACAO\n" +
            "Andarilho: 10 | Turista Infectado: 20 | Trabalhador Rural: 40\n" +
            "Municao ou kit medico: 5\n" +
            "Vitoria: 500 + 2 por segundo restante + 3 por ponto de vida\n\n" +
            "DERROTA\n" +
            "Vida chegar a zero ou o tempo acabar.";

        AtualizarTexto();
    }

    public void EscolherCapitao()
    {
        PlayerPrefs.SetInt("personagem", 0);
        AtualizarTexto();
    }

    public void EscolherCapita()
    {
        PlayerPrefs.SetInt("personagem", 1);
        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        if (PlayerPrefs.GetInt("personagem", 0) == 0)
        {
            textoPersonagem.text = "Personagem: Capitao Silva";
        }
        else
        {
            textoPersonagem.text = "Personagem: Capita Silva";
        }
    }

    public void Jogar()
    {
        SceneManager.LoadScene(nomeDaFase);
    }

    public void Sair()
    {
        Application.Quit();
    }
}
