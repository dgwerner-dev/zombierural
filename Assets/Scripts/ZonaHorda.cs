using UnityEngine;

// Area do abrigo nas montanhas. Quando o jogador entra, a horda final aparece.
[RequireComponent(typeof(BoxCollider2D))]
public class ZonaHorda : MonoBehaviour
{
    private bool ativada = false;

    void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (ativada || !other.CompareTag("Player"))
        {
            return;
        }

        ativada = true;
        GameManager.instance.IniciarHorda();
    }
}
