using System.Collections;
using UnityEngine;

// MECÁNICA MEDIA: Plataformas que se derrumban.
// Al pisarla tiembla y cambia de color (aviso), luego cae y, pasado un tiempo, se regenera.
[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaDerrumbe : MonoBehaviour
{
    [Header("Tiempos")]
    [SerializeField, Min(0f)] private float retardoCaida = 0.8f;
    [SerializeField, Min(0.1f)] private float tiempoCayendo = 1.2f;
    [SerializeField, Min(0.1f)] private float tiempoRegeneracion = 3f;

    [Header("Aviso visual")]
    [SerializeField] private Color colorAviso = new Color(1f, 0.5f, 0.5f);
    [SerializeField, Min(0f)] private float intensidadTemblor = 0.05f;

    [Header("Caída")]
    [SerializeField, Min(0.1f)] private float gravedadCaida = 3f;

    private Rigidbody2D fisica;
    private Collider2D colisionador;
    private SpriteRenderer renderizador;

    private Vector2 posicionInicial;
    private Color colorOriginal;
    private bool derrumbandose;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        colisionador = GetComponent<Collider2D>();
        renderizador = GetComponentInChildren<SpriteRenderer>();

        fisica.bodyType = RigidbodyType2D.Kinematic;
        fisica.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (colisionador == null)
            Debug.LogError("La plataforma que se derrumba necesita un Collider2D (no trigger)", this);
    }

    private void Start()
    {
        posicionInicial = fisica.position;
        if (renderizador != null)
            colorOriginal = renderizador.color;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (derrumbandose || !collision.gameObject.CompareTag("Player")) return;

        // Sólo se derrumba si el jugador la pisa desde arriba (no si la golpea por debajo o por un lado).
        bool jugadorEncima = collision.collider.bounds.min.y >= colisionador.bounds.max.y - 0.1f;
        if (jugadorEncima)
            StartCoroutine(Derrumbar());
    }

    private IEnumerator Derrumbar()
    {
        derrumbandose = true;

        // 1. Aviso: tiembla y cambia de color.
        if (renderizador != null)
            renderizador.color = colorAviso;

        float transcurrido = 0f;
        while (transcurrido < retardoCaida)
        {
            Vector2 temblor = Random.insideUnitCircle * intensidadTemblor;
            fisica.MovePosition(posicionInicial + temblor);
            transcurrido += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // 2. Cae: se vuelve dinámica y deja de ser sólida.
        colisionador.enabled = false;
        fisica.bodyType = RigidbodyType2D.Dynamic;
        fisica.gravityScale = gravedadCaida;

        yield return new WaitForSeconds(tiempoCayendo);

        // 3. Desaparece y vuelve a su sitio.
        if (renderizador != null)
            renderizador.enabled = false;

        fisica.bodyType = RigidbodyType2D.Kinematic;
        fisica.linearVelocity = Vector2.zero;
        fisica.position = posicionInicial;

        yield return new WaitForSeconds(tiempoRegeneracion);

        // 4. Se regenera.
        if (renderizador != null)
        {
            renderizador.color = colorOriginal;
            renderizador.enabled = true;
        }
        colisionador.enabled = true;
        derrumbandose = false;
    }
}
