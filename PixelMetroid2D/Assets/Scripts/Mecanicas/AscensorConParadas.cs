using UnityEngine;

// MECÁNICA MEDIA: Ascensores con paradas.
// Variante de PlataformaMovil que recorre varias paradas, espera en cada una
// y, opcionalmente, sólo arranca cuando el jugador se sube o cuando la activa un Interruptor.
[RequireComponent(typeof(Rigidbody2D))]
public class AscensorConParadas : MonoBehaviour, IPlataformaMovil
{
    [Header("Recorrido")]
    [SerializeField] private Transform[] paradas;
    [SerializeField, Min(0f)] private float velocidad = 2f;
    [SerializeField, Min(0f)] private float tiempoEspera = 1.5f;

    [Header("Activación")]
    [Tooltip("Si está marcado, en cada parada espera a que el jugador esté encima para continuar.")]
    [SerializeField] private bool esperarAlJugador = false;
    [Tooltip("Si se desmarca, el ascensor está parado hasta que un Interruptor llame a Activar().")]
    [SerializeField] private bool activoAlInicio = true;

    private Rigidbody2D fisica;
    private const float tolerancia = 0.01f;

    private int indiceActual;
    private int indiceObjetivo;
    private int direccion = 1;
    private bool enParada = true;
    private float esperaRestante;
    private bool activo;
    private bool jugadorEncima;

    public Vector2 Velocidad { get; private set; }

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        fisica.bodyType = RigidbodyType2D.Kinematic;
    }

    private void Start()
    {
        if (paradas == null || paradas.Length < 2)
        {
            Debug.LogError("Asigna al menos dos paradas al ascensor.", this);
            enabled = false;
            return;
        }

        fisica.position = (Vector2)paradas[0].position;
        indiceActual = 0;
        esperaRestante = tiempoEspera;
        activo = activoAlInicio;
    }

    private void FixedUpdate()
    {
        Velocidad = Vector2.zero;

        if (!activo) return;

        if (enParada)
        {
            esperaRestante -= Time.fixedDeltaTime;
            if (esperaRestante > 0f) return;
            if (esperarAlJugador && !jugadorEncima) return;

            // Elegimos la siguiente parada (ida y vuelta).
            if (indiceActual + direccion >= paradas.Length || indiceActual + direccion < 0)
                direccion = -direccion;

            indiceObjetivo = indiceActual + direccion;
            enParada = false;
        }

        Vector2 destino = paradas[indiceObjetivo].position;
        Vector2 siguiente = Vector2.MoveTowards(fisica.position, destino, velocidad * Time.fixedDeltaTime);

        Velocidad = (siguiente - fisica.position) / Time.fixedDeltaTime;
        fisica.MovePosition(siguiente);

        if (Vector2.Distance(siguiente, destino) <= tolerancia)
        {
            indiceActual = indiceObjetivo;
            enParada = true;
            esperaRestante = tiempoEspera;
        }
    }

    // Llamado desde un Interruptor.
    public void Activar() => activo = true;
    public void Desactivar() => activo = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            jugadorEncima = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            jugadorEncima = false;
    }

    private void OnDrawGizmos()
    {
        if (paradas == null || paradas.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < paradas.Length; i++)
        {
            if (paradas[i] == null) continue;
            Gizmos.DrawWireSphere(paradas[i].position, 0.2f);
            if (i + 1 < paradas.Length && paradas[i + 1] != null)
                Gizmos.DrawLine(paradas[i].position, paradas[i + 1].position);
        }
    }
}
