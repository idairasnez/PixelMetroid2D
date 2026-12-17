using UnityEngine;

// Zona invisible bajo el nivel: si el jugador cae (por ejemplo, de una plataforma que se derrumba
// o intermitente) pierde una vida y reaparece en el último checkpoint.
[RequireComponent(typeof(Collider2D))]
public class ZonaMuerte : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.ReaparecerJugador();
            jugador.Quitarvidas();
        }
    }
}
