using System.Collections;
using UnityEngine;

// MECÁNICA BAJA-MEDIA: Plataformas intermitentes.
// Alternan entre aparecer y desaparecer. Poniendo varias con distinto "desfase" se crea un patrón.
public class PlataformaIntermitente : MonoBehaviour
{
    [Header("Patrón")]
    [SerializeField, Min(0.1f)] private float tiempoVisible = 4f;
    [SerializeField, Min(0.1f)] private float tiempoOculta = 1.2f;
    [Tooltip("Segundos de espera antes de empezar el ciclo. Sirve para desincronizar varias plataformas.")]
    [SerializeField, Min(0f)] private float desfase = 0f;
    [SerializeField] private bool empiezaVisible = true;

    [Header("Aviso antes de desaparecer")]
    [SerializeField, Min(0f)] private float tiempoAviso = 1f;
    [SerializeField, Min(0.02f)] private float intervaloParpadeo = 0.15f;

    private Renderer[] renderizadores;
    private Collider2D[] colisionadores;

    private void Awake()
    {
        // Funciona con SpriteRenderer o con un Tilemap (TilemapRenderer + TilemapCollider2D).
        renderizadores = GetComponentsInChildren<Renderer>();
        colisionadores = GetComponentsInChildren<Collider2D>();

        if (colisionadores.Length == 0)
            Debug.LogError("La plataforma intermitente necesita un Collider2D", this);
    }

    private void Start()
    {
        tiempoAviso = Mathf.Min(tiempoAviso, tiempoVisible);
        StartCoroutine(Ciclo());
    }

    private IEnumerator Ciclo()
    {
        MostrarPlataforma(empiezaVisible);

        if (desfase > 0f)
            yield return new WaitForSeconds(desfase);

        bool visible = empiezaVisible;

        while (true)
        {
            if (visible)
            {
                MostrarPlataforma(true);
                yield return new WaitForSeconds(tiempoVisible - tiempoAviso);
                yield return Parpadear();
                MostrarPlataforma(false);
                visible = false;
            }
            else
            {
                MostrarPlataforma(false);
                yield return new WaitForSeconds(tiempoOculta);
                visible = true;
            }
        }
    }

    private IEnumerator Parpadear()
    {
        float transcurrido = 0f;
        bool encendido = true;

        while (transcurrido < tiempoAviso)
        {
            encendido = !encendido;
            foreach (Renderer r in renderizadores)
                r.enabled = encendido;

            yield return new WaitForSeconds(intervaloParpadeo);
            transcurrido += intervaloParpadeo;
        }
    }

    private void MostrarPlataforma(bool mostrar)
    {
        foreach (Renderer r in renderizadores)
            r.enabled = mostrar;

        foreach (Collider2D c in colisionadores)
            c.enabled = mostrar;
    }
}
