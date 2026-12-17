using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class ControlEnemigo : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    private Vector2 posicionInicial;

    public Vector2 posicionFinal;

    private Boolean movimientoHaciaArriba = true;
    [SerializeField] private float tolerancia = 0.1f;

    [SerializeField]
    private SpriteRenderer renderizador;

    private Vector2 posicionObjetivo;

    private Rigidbody2D fisica;

    // MECÁNICA ENEMIGO: Detenerse durante la patrulla.
    [Header("Pausa en la patrulla")]
    [Tooltip("Segundos que se queda parado al llegar a cada extremo. 0 = no se para.")]
    [SerializeField, Min(0f)] private float tiempoPausa = 1.2f;
    [Tooltip("Mientras está parado mira a un lado y a otro.")]
    [SerializeField] private bool mirarAmbosLados = true;
    private float pausaRestante;
    private Animator animador;

    // MECÁNICA ENEMIGO: Derrotarlo saltando encima.
    [Header("Derrotar saltando encima")]
    [SerializeField] private bool sePuedeAplastar = true;
    [SerializeField, Min(0f)] private float fuerzaRebote = 6f;
    [SerializeField, Min(0)] private int puntosAlDerrotar = 1;
    private Collider2D colisionador;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        animador = GetComponent<Animator>();
        colisionador = GetComponent<Collider2D>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (velocidad <= 0)
            return;

        if (pausaRestante > 0f)
        {
            Pausar();
            return;
        }

        posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            movimientoHaciaArriba = !movimientoHaciaArriba;
            posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial; //esto se denomina centinela

            if (tiempoPausa > 0f)
            {
                pausaRestante = tiempoPausa;
                if (animador != null) animador.speed = 0f; // congela la animación de andar
                return;
            }
        }
        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.deltaTime));

        OrientarSprite();

    }

    private void Pausar()
    {
        pausaRestante -= Time.fixedDeltaTime;

        // Mira a un lado durante la primera mitad de la pausa y al otro durante la segunda.
        if (mirarAmbosLados && renderizador != null && pausaRestante < tiempoPausa * 0.5f)
        {
            float direccion = posicionObjetivo.x - fisica.position.x;
            if (Mathf.Abs(direccion) > 0.1f)
                renderizador.flipX = direccion > 0f; // segunda mitad: mira hacia donde va a ir
        }

        if (pausaRestante <= 0f && animador != null)
            animador.speed = 1f;
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
            return;
        float direccion = posicionObjetivo.x - fisica.position.x;


        if (direccion > 0.1f)
        {
            renderizador.flipX = true;
        }
        else if (direccion < -0.1f)
        {
            renderizador.flipX = false;
        }

    }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Player")) return;

            bool derrotado = CombateEnemigo.ResolverContacto(collision, colisionador,
                                                             sePuedeAplastar, fuerzaRebote, puntosAlDerrotar);
            if (derrotado)
                CombateEnemigo.Morir(this);
        }

}
