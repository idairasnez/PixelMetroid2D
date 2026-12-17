using UnityEngine;

// MECÁNICA BAJA: Checkpoints activables.
// Evoluciona el SpawnPoint: al tocar la bandera, el punto de reaparición del jugador pasa a ser este.
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("Reaparición")]
    [Tooltip("Punto donde reaparecerá el jugador. Si se deja vacío se usa el propio checkpoint.")]
    [SerializeField] private Transform puntoReaparicion;

    [Header("Aspecto")]
    [SerializeField] private SpriteRenderer renderizador;
    [SerializeField] private Sprite spriteInactivo;
    [SerializeField] private Sprite spriteActivo;
    [SerializeField] private Color colorInactivo = Color.gray;
    [SerializeField] private Color colorActivo = Color.white;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoActivar;

    private static Checkpoint checkpointActivo;
    private bool activo;

    private void Awake()
    {
        if (renderizador == null)
            renderizador = GetComponentInChildren<SpriteRenderer>();

        if (!GetComponent<Collider2D>().isTrigger)
            Debug.LogError("El Collider2D del checkpoint debe tener marcado Is Trigger", this);
    }

    private void Start()
    {
        MostrarEstado();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (activo || !collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            Activar(jugador);
        }
        else
        {
            Debug.LogError("El objeto Player necesita un componente MovimientoJugador");
        }
    }

    private void Activar(MovimientoJugador jugador)
    {
        // Sólo puede haber un checkpoint activo: apagamos el anterior.
        if (checkpointActivo != null && checkpointActivo != this)
            checkpointActivo.Desactivar();

        checkpointActivo = this;
        activo = true;

        jugador.CambiarSpawnPoint(puntoReaparicion != null ? puntoReaparicion : transform);

        AudioSource audioJugador = jugador.GetComponent<AudioSource>();
        if (sonidoActivar != null && audioJugador != null)
            audioJugador.PlayOneShot(sonidoActivar);

        MostrarEstado();
    }

    private void Desactivar()
    {
        activo = false;
        MostrarEstado();
    }

    private void MostrarEstado()
    {
        if (renderizador == null) return;

        Sprite sprite = activo ? spriteActivo : spriteInactivo;
        if (sprite != null)
            renderizador.sprite = sprite;

        renderizador.color = activo ? colorActivo : colorInactivo;
    }

    private void OnDestroy()
    {
        if (checkpointActivo == this)
            checkpointActivo = null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Vector3 punto = puntoReaparicion != null ? puntoReaparicion.position : transform.position;
        Gizmos.DrawWireSphere(punto, 0.3f);
    }
}
