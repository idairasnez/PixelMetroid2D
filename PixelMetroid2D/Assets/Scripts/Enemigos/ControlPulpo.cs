using UnityEngine;

// ENEMIGO PULPO.
// MECÁNICA ENEMIGO: Preparar una emboscada.
//   Permanece escondido (invisible y sin colisión) hasta que el jugador entra en su zona.
//   Entonces sale, persigue al jugador durante unos segundos y vuelve a esconderse.
// MECÁNICA ENEMIGO: Derrotarlo saltando encima (igual que el cangrejo).
[RequireComponent(typeof(Rigidbody2D))]
public class ControlPulpo : MonoBehaviour
{
    private enum Estado { Escondido, Saliendo, Persiguiendo, Volviendo }

    [Header("Zona de emboscada")]
    [Tooltip("Centro de la zona que vigila. Si se deja vacío se usa la posición del pulpo.")]
    [SerializeField] private Transform zonaEmboscada;
    [SerializeField] private Vector2 tamanoZona = new Vector2(6f, 4f);

    [Header("Ataque")]
    [Tooltip("Hacia dónde sale desde el escondite (por ejemplo 0,2 = sale hacia arriba).")]
    [SerializeField] private Vector2 desplazamientoSalida = new Vector2(0f, 2f);
    [SerializeField, Min(0.1f)] private float velocidadSalida = 6f;
    [SerializeField, Min(0.1f)] private float velocidadPersecucion = 2.5f;
    [SerializeField, Min(0.1f)] private float tiempoPersecucion = 3f;
    [Tooltip("Distancia horizontal máxima que se aleja de su escondite.")]
    [SerializeField, Min(0.5f)] private float distanciaMaxima = 5f;
    [SerializeField, Min(0f)] private float tiempoRecarga = 2f;

    [Header("Derrotar saltando encima")]
    [SerializeField] private bool sePuedeAplastar = true;
    [SerializeField, Min(0f)] private float fuerzaRebote = 6f;
    [SerializeField, Min(0)] private int puntosAlDerrotar = 2;

    [Header("Aspecto")]
    [SerializeField] private SpriteRenderer renderizador;
    [Tooltip("Marca si el sprite original mira a la izquierda (como el cangrejo).")]
    [SerializeField] private bool spriteMiraIzquierda = true;

    private Rigidbody2D fisica;
    private Collider2D colisionador;
    private Animator animador;

    private Estado estado = Estado.Escondido;
    private Vector2 posicionEscondite;
    private Transform jugador;
    private float temporizador;
    private const float tolerancia = 0.05f;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        fisica.bodyType = RigidbodyType2D.Kinematic;
        colisionador = GetComponent<Collider2D>();
        animador = GetComponent<Animator>();

        if (renderizador == null)
            renderizador = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        posicionEscondite = fisica.position;
        Esconder();
    }

    private void FixedUpdate()
    {
        switch (estado)
        {
            case Estado.Escondido:
                temporizador -= Time.fixedDeltaTime;
                if (temporizador <= 0f && BuscarJugadorEnZona())
                    Aparecer();
                break;

            case Estado.Saliendo:
                if (MoverHacia(posicionEscondite + desplazamientoSalida, velocidadSalida))
                {
                    estado = Estado.Persiguiendo;
                    temporizador = tiempoPersecucion;
                }
                break;

            case Estado.Persiguiendo:
                Perseguir();
                break;

            case Estado.Volviendo:
                if (MoverHacia(posicionEscondite, velocidadSalida))
                    Esconder();
                break;
        }
    }

    private bool BuscarJugadorEnZona()
    {
        Vector2 centro = zonaEmboscada != null ? (Vector2)zonaEmboscada.position : posicionEscondite;
        Collider2D[] encontrados = Physics2D.OverlapBoxAll(centro, tamanoZona, 0f);

        foreach (Collider2D c in encontrados)
        {
            if (c.CompareTag("Player"))
            {
                jugador = c.transform;
                return true;
            }
        }
        return false;
    }

    private void Perseguir()
    {
        temporizador -= Time.fixedDeltaTime;
        if (temporizador <= 0f || jugador == null)
        {
            estado = Estado.Volviendo;
            return;
        }

        // Se mueve en horizontal hacia el jugador, a la altura del ataque y sin alejarse demasiado.
        float alturaAtaque = posicionEscondite.y + desplazamientoSalida.y;
        float xObjetivo = Mathf.Clamp(jugador.position.x,
                                      posicionEscondite.x - distanciaMaxima,
                                      posicionEscondite.x + distanciaMaxima);
        MoverHacia(new Vector2(xObjetivo, alturaAtaque), velocidadPersecucion);
    }

    // Devuelve true cuando ha llegado al destino.
    private bool MoverHacia(Vector2 destino, float rapidez)
    {
        Vector2 siguiente = Vector2.MoveTowards(fisica.position, destino, rapidez * Time.fixedDeltaTime);
        Orientar(siguiente.x - fisica.position.x);
        fisica.MovePosition(siguiente);
        return Vector2.Distance(siguiente, destino) <= tolerancia;
    }

    private void Orientar(float direccion)
    {
        if (renderizador == null || Mathf.Abs(direccion) < 0.001f) return;
        bool vaDerecha = direccion > 0f;
        renderizador.flipX = spriteMiraIzquierda ? vaDerecha : !vaDerecha;
    }

    private void Aparecer()
    {
        estado = Estado.Saliendo;
        MostrarPulpo(true);
    }

    private void Esconder()
    {
        estado = Estado.Escondido;
        temporizador = tiempoRecarga;
        fisica.position = posicionEscondite;
        MostrarPulpo(false);
    }

    private void MostrarPulpo(bool mostrar)
    {
        if (renderizador != null) renderizador.enabled = mostrar;
        if (colisionador != null) colisionador.enabled = mostrar;
        if (animador != null) animador.enabled = mostrar;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        bool derrotado = CombateEnemigo.ResolverContacto(collision, colisionador,
                                                         sePuedeAplastar, fuerzaRebote, puntosAlDerrotar);
        if (derrotado)
            CombateEnemigo.Morir(this);
        else
            estado = Estado.Volviendo; // tras golpear al jugador se retira
    }

    private void OnDrawGizmos()
    {
        Vector3 centro = zonaEmboscada != null ? zonaEmboscada.position : transform.position;
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.8f);
        Gizmos.DrawWireCube(centro, tamanoZona);

        Vector3 origen = Application.isPlaying ? (Vector3)posicionEscondite : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(origen, origen + (Vector3)desplazamientoSalida);
    }
}
