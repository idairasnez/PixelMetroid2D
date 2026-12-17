using UnityEngine;

// MECÁNICA MEDIA: Interruptores y puertas (parte de la puerta).
// La puerta se desliza para abrirse cuando un Interruptor la activa.
[RequireComponent(typeof(Rigidbody2D))]
public class Puerta : MonoBehaviour
{
    [Tooltip("Cuánto se desplaza la puerta al abrirse (por defecto, sube 3 unidades).")]
    [SerializeField] private Vector2 desplazamientoApertura = new Vector2(0f, 3f);
    [SerializeField, Min(0.1f)] private float velocidad = 3f;
    [SerializeField] private bool abiertaAlInicio = false;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoPuerta;

    private Rigidbody2D fisica;
    private AudioSource efectoSonido;
    private Vector2 posicionCerrada;
    private bool abierta;

    public bool EstaAbierta => abierta;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        fisica.bodyType = RigidbodyType2D.Kinematic;
        efectoSonido = GetComponent<AudioSource>();
    }

    private void Start()
    {
        posicionCerrada = fisica.position;
        abierta = abiertaAlInicio;
        if (abierta)
            fisica.position = posicionCerrada + desplazamientoApertura;
    }

    private void FixedUpdate()
    {
        Vector2 destino = abierta ? posicionCerrada + desplazamientoApertura : posicionCerrada;
        if (fisica.position != destino)
            fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocidad * Time.fixedDeltaTime));
    }

    public void Abrir() => CambiarEstado(true);
    public void Cerrar() => CambiarEstado(false);
    public void Alternar() => CambiarEstado(!abierta);

    private void CambiarEstado(bool abrir)
    {
        if (abierta == abrir) return;
        abierta = abrir;

        if (sonidoPuerta != null && efectoSonido != null)
            efectoSonido.PlayOneShot(sonidoPuerta);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origen = Application.isPlaying ? (Vector3)posicionCerrada : transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origen, origen + (Vector3)desplazamientoApertura);
        Gizmos.DrawWireCube(origen + (Vector3)desplazamientoApertura, Vector3.one * 0.3f);
    }
}
