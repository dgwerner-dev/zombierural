using UnityEngine;

// Helicoptero de evacuacao. So deixa o jogador embarcar depois de eliminar a horda final.
[RequireComponent(typeof(BoxCollider2D))]
public class Helicoptero : MonoBehaviour
{
    public bool liberado = false;

    void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    public void Liberar()
    {
        liberado = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (liberado)
        {
            GameManager.instance.Vitoria();
        }
        else
        {
            GameManager.instance.MostrarMensagem("Elimine toda a horda antes de embarcar!", 2f);
        }
    }
}
