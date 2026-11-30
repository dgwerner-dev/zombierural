using UnityEngine;

// Troca os sprites de um SpriteRenderer em sequencia (animacao simples, sem Animator).
// Os quadros sao preenchidos pelo script de Editor (Zombie Rural > 1 - Montar MainScene).
public class AnimacaoSprite : MonoBehaviour
{
    public Sprite[] parado;
    public Sprite[] andando;
    public Sprite[] atacando;
    public Sprite[] morrendo;

    public float quadrosPorSegundo = 12f;

    private SpriteRenderer sr;
    private Sprite[] atual;
    private int quadro = 0;
    private float tempo = 0f;
    private bool repetir = true;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Tocar(Sprite[] quadros, bool repetirAnimacao)
    {
        if (quadros == null || quadros.Length == 0)
        {
            return;
        }

        // ja esta tocando essa animacao
        if (quadros == atual)
        {
            return;
        }

        atual = quadros;
        quadro = 0;
        tempo = 0f;
        repetir = repetirAnimacao;
        sr.sprite = atual[0];
    }

    void Update()
    {
        if (atual == null)
        {
            return;
        }

        tempo += Time.deltaTime;
        int novoQuadro = (int)(tempo * quadrosPorSegundo);

        if (repetir)
        {
            novoQuadro = novoQuadro % atual.Length;
        }
        else if (novoQuadro >= atual.Length)
        {
            novoQuadro = atual.Length - 1;
        }

        if (novoQuadro != quadro)
        {
            quadro = novoQuadro;
            sr.sprite = atual[quadro];
        }
    }
}
