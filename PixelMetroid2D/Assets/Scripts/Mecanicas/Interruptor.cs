using UnityEngine;

// MECÁNICA MEDIA: Interruptores y puertas (parte del interruptor).
// Al tocarlo abre una o varias puertas y/o pone en marcha uno o varios ascensores.
[RequireComponent(typeof(Collider2D))]
public class Interruptor : MonoBehaviour
{
    [Header("Qué activa")]
    [SerializeField] private Puerta[] puertas;
    [SerializeField] private AscensorConParadas[] ascensores;

    [Header("Comportamiento")]
    [Tooltip("Marcado: se activa una sola vez. Desmarcado: funciona como palanca (activa / desactiva).")]
    [SerializeField] private bool soloUnaVez = true;

    [Header("Aspecto")]
    [SerializeField] private SpriteRenderer renderizador;
    [SerializeField] private Sprite spriteApagado;
    [SerializeField] private Sprite spriteEncendido;
    [SerializeField] private Color colorApagado = Color.white;
    [SerializeField] private Color colorEncendido = Color.green;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoInterruptor;

    private bool encendido;

    private void Awake()
    {
        if (renderizador == null)
            renderizador = GetComponentInChildren<SpriteRenderer>();

        if (!GetComponent<Collider2D>().isTrigger)
            Debug.LogError("El Collider2D del interruptor debe tener marcado Is Trigger", this);
    }

    private void Start()
    {
        MostrarEstado();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (encendido && soloUnaVez) return;

        encendido = !encendido;

        foreach (Puerta puerta in puertas)
        {
            if (puerta == null) continue;
            if (encendido) puerta.Abrir(); else puerta.Cerrar();
        }

        foreach (AscensorConParadas ascensor in ascensores)
        {
            if (ascensor == null) continue;
            if (encendido) ascensor.Activar(); else ascensor.Desactivar();
        }

        AudioSource audioJugador = collision.GetComponent<AudioSource>();
        if (sonidoInterruptor != null && audioJugador != null)
            audioJugador.PlayOneShot(sonidoInterruptor);

        MostrarEstado();
    }

    private void MostrarEstado()
    {
        if (renderizador == null) return;

        Sprite sprite = encendido ? spriteEncendido : spriteApagado;
        if (sprite != null)
            renderizador.sprite = sprite;

        renderizador.color = encendido ? colorEncendido : colorApagado;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        if (puertas != null)
            foreach (Puerta p in puertas)
                if (p != null) Gizmos.DrawLine(transform.position, p.transform.position);
        if (ascensores != null)
            foreach (AscensorConParadas a in ascensores)
                if (a != null) Gizmos.DrawLine(transform.position, a.transform.position);
    }
}
