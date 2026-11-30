using UnityEngine;

public enum TipoItem
{
    Municao,
    KitMedico
}

[RequireComponent(typeof(CircleCollider2D))]
public class Item : MonoBehaviour
{
    public TipoItem tipo;
    public int quantidade = 10; // municao recuperada ou vida recuperada
    public int pontos = 5;

    void Reset()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jogador = other.GetComponent<PlayerController>();
        if (jogador == null)
        {
            return;
        }

        if (tipo == TipoItem.Municao)
        {
            jogador.AdicionarMunicao(quantidade);
            GameManager.instance.MostrarMensagem("+" + quantidade + " municao", 1.5f);
        }
        else
        {
            jogador.Curar(quantidade);
            GameManager.instance.MostrarMensagem("+" + quantidade + " de vida", 1.5f);
        }

        GameManager.instance.AdicionarPontos(pontos);
        Destroy(gameObject);
    }
}
