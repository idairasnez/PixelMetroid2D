using System.Collections;
using UnityEngine;

// MECÁNICA MEDIA (extra): Trampas temporizadas.
// Pinchos que salen y se esconden periódicamente. Sólo hacen daño mientras están fuera.
[RequireComponent(typeof(Collider2D))]
public class TrampaTemporizada : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float tiempoActiva = 1.5f;
    [SerializeField, Min(0.1f)] private float tiempoInactiva = 2f;
    [SerializeField, Min(0f)] private float desfase = 0f;
    [Tooltip("Segundos de aviso (parpadeo) antes de que salgan los pinchos.")]
    [SerializeField, Min(0f)] private float tiempoAviso = 0.5f;

    [Header("Aspecto")]
    [SerializeField] private SpriteRenderer renderizador;
    [SerializeField] private Color colorInactiva = new Color(1f, 1f, 1f, 0.25f);

    private bool activa;
    private Color colorOriginal;

    private void Awake()
    {
        if (renderizador == null)
            renderizador = GetComponentInChildren<SpriteRenderer>();
        if (renderizador != null)
            colorOriginal = renderizador.color;

        if (!GetComponent<Collider2D>().isTrigger)
            Debug.LogError("El Collider2D de la trampa debe tener marcado Is Trigger", this);
    }

    private void Start()
    {
        StartCoroutine(Ciclo());
    }

    private IEnumerator Ciclo()
    {
        CambiarEstado(false);
        if (desfase > 0f)
            yield return new WaitForSeconds(desfase);

        while (true)
        {
            CambiarEstado(false);
            yield return new WaitForSeconds(Mathf.Max(0f, tiempoInactiva - tiempoAviso));

            // Aviso parpadeando
            float t = 0f;
            while (t < tiempoAviso)
            {
                if (renderizador != null)
                    renderizador.color = renderizador.color == colorInactiva ? colorOriginal : colorInactiva;
                yield return new WaitForSeconds(0.1f);
                t += 0.1f;
            }

            CambiarEstado(true);
            yield return new WaitForSeconds(tiempoActiva);
        }
    }

    private void CambiarEstado(bool estaActiva)
    {
        activa = estaActiva;
        if (renderizador != null)
            renderizador.color = activa ? colorOriginal : colorInactiva;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!activa || !collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.ReaparecerJugador();
            jugador.Quitarvidas();
        }
    }
}
