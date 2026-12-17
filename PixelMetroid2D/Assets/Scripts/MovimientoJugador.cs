using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private Transform spawnPoint;
    public float velocity;

    [SerializeField] private InputActionReference accionMover;

    [Header("Salto")]
    [SerializeField] private InputActionReference accionSaltar;

    public float fuerzaImpulso = 5f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;

    private Animator animador;

    private Vector2 entradaX;
    private bool saltoPendiente;
    private bool estaTocandoSuelo;

    [SerializeField]
    private float longitudRaycast = 1.6f;
    private float umbralCarrera = 0.1f;

    [Header("Tiempo")]
    private float tiempoInicio;
    private float tiempoReal;
    [SerializeField, Min(1)] private int tiempoLimiteNivel = 100;
    [SerializeField] private int tiempoEmpleado;

    [Header("Puntuación")]
    [SerializeField] private int puntuacion;

    [Header("Salud")]
    [SerializeField] private int vidas = 3;

    [Header("Canvas")]
    [SerializeField] private Canvas canvasInterfaz;

    private ControlHUD hud;
    private ControlDatos controlDatos;

    [Header("Audio")]
    [SerializeField] private AudioClip saltoSonido;
    [SerializeField] private AudioClip vidasSonido;
    private AudioSource efectoSonido;



    public int Vidas => vidas;
    private Color colorOriginal;
    [SerializeField, Min(0.01f)] private float segundosInvulnerable = 1f;
    private bool vulnerable = true;

    // Velocidad de la plataforma (móvil o ascensor) sobre la que está el jugador.
    private Vector2 velocidadPlataforma;


    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponent <SpriteRenderer>();
        animador = GetComponent<Animator>();
        efectoSonido = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (renderizador != null)
            colorOriginal = renderizador.color;
        else
            Debug.LogError("El jugador no tiene asignado el objeto Sprite Renderer.");

        tiempoInicio = Time.time;

        controlDatos = ControlDatos.Instancia;
        if (controlDatos == null)
        {
            Debug.LogError("Añade Control Datos al nivel");
        }
        else
            controlDatos.ReiniciarPartida();

        inicializarHud();
    }

    // Update is called once per frame
    private void Update()
    {
        entradaX = accionMover.action.ReadValue<Vector2>();

        ComprobarFinJuego();
        SaltoJugador();
        AnimarJugador();
        hud.SetPowerUps(GameObject.FindGameObjectsWithTag("PowerUp").Length);
    }

    private void inicializarHud()
    {
        if (canvasInterfaz != null)
        {
            hud = canvasInterfaz.GetComponent<ControlHUD>();
        }
        else
            Debug.LogError("Asigna el objeto Canvas con el componente ControlHud al atributo Canvas del jugador");

        if (hud != null)
        {
            hud.SetVidas(vidas);
            hud.SetTiempo(tiempoLimiteNivel);
            hud.SetPowerUps(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        } else
            Debug.LogError("Asigna el objeto Canvas con el componente ControlHud al atributo Canvas del jugador");
    }

    private void ComprobarFinJuego()
    {
  
        tiempoReal = Time.time - tiempoInicio;
        tiempoEmpleado = Mathf.FloorToInt(tiempoReal);

        int segundosRestantes = Mathf.CeilToInt(tiempoLimiteNivel - tiempoReal);
        hud.SetTiempo(segundosRestantes);

        if(tiempoEmpleado >= tiempoLimiteNivel)
        {
            FinJuego();
            return;
        }
    }

    private void SaltoJugador()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);

        estaTocandoSuelo = hit.collider != null;

        // Si estamos sobre una plataforma que se mueve, nos movemos con ella.
        IPlataformaMovil plataforma = estaTocandoSuelo ? hit.collider.GetComponentInParent<IPlataformaMovil>() : null;
        velocidadPlataforma = plataforma != null ? plataforma.Velocidad : Vector2.zero;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;

        Debug.DrawRay(transform.position, Vector2.down * longitudRaycast, colorRayo);

        if (accionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo)
        {
            saltoPendiente = true;
        }
    }

    private void AnimarJugador()
    {
        if (animador == null)
            return;

        if (!estaTocandoSuelo)
        {
            animador.Play("JugadorSaltando");
        }
        else if (Mathf.Abs(entradaX.x * velocity) > umbralCarrera)
        {
            animador.Play("JugadorCorriendo");
        }
        else
            animador.Play("JugadorParado");
    }

    private void OnEnable()
    {
        if (accionMover == null || accionMover.action == null)
        {
            Debug.Log("Asigna mapa de acción Player/Mover en Acción mover");
            enabled = false;
            return;
        }

        accionMover.action.Enable();

        if (accionSaltar == null || accionSaltar.action == null)
        {
            Debug.Log("Asigna mapa de acción Player/Saltar en Acción saltar");
            enabled = false;
            return;
        }

        accionSaltar.action.Enable();
    }

    private void OnDisable()
    {
        if (accionMover != null && accionMover.action != null)
        {
            accionMover.action.Disable();
        }

        if (accionSaltar != null && accionSaltar.action != null)
        {
            accionSaltar.action.Disable();
        }

    }

    private void FixedUpdate()
    {
        MoverJugador();
        OrientarSprite();

    }

    private void MoverJugador()
    {
        fisica.linearVelocity = new Vector2(entradaX.x * velocity + velocidadPlataforma.x, fisica.linearVelocity.y);
        if (saltoPendiente)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);

            if (saltoSonido != null && efectoSonido != null)
                efectoSonido.PlayOneShot(saltoSonido);
        }

        saltoPendiente = false;
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
            return;

        // Usamos la entrada del jugador (y no la velocidad) para que no se gire al ir sobre una plataforma móvil.
        if(entradaX.x>0)
        {
            renderizador.flipX = false;
        }
        else if (entradaX.x<0)
        {
            renderizador.flipX = true;
        }
    }

    public void ReaparecerJugador()
    {

        if (spawnPoint == null)
        {
            Debug.Log("Asigna un SpawnPoint al objeto jugador", this);
            enabled = false;
            return;
        }

        fisica.position = (Vector2)spawnPoint.position;
        fisica.linearVelocity = Vector2.zero;
    }

    // Usado por los Checkpoint: cambia el punto donde reaparece el jugador.
    public void CambiarSpawnPoint(Transform nuevoSpawnPoint)
    {
        if (nuevoSpawnPoint == null) return;
        spawnPoint = nuevoSpawnPoint;
    }

    // Usado al derrotar a un enemigo saltando encima.
    public void Rebotar(float fuerza)
    {
        fisica.linearVelocity = new Vector2(fisica.linearVelocity.x, fuerza);
    }

    public void IncrementarPuntos(int cantidad)
    {
        if (cantidad <= 0) return;
        puntuacion += cantidad;
    }

    public void Quitarvidas()
    {
        if (!vulnerable) return;
        vulnerable = false;
        vidas--;

        if (vidasSonido != null && efectoSonido != null)
            efectoSonido.PlayOneShot(vidasSonido);

        hud.SetVidas(vidas);

        if(renderizador != null)
        {
            renderizador.color = Color.blue;
        }

        if (vidas <= 0)
        {
            FinJuego();
            return;
        }

        Invoke(nameof(HacerVulnerable), segundosInvulnerable);
    }

    private void HacerVulnerable()
    {
        vulnerable = true;
        if (renderizador != null)
            renderizador.color = colorOriginal;
    }

    private void FinJuego()
    {
        if (controlDatos == null)
        {
            Debug.LogError("Falta el objeto Control Datos para poder guardar el resultado de la partida", this);
            return;
        }

        controlDatos.GuardarResultado(false, 0);
        SceneManager.LoadScene("FinNivel");

    }

    public void Victoria()
    {
        puntuacion = vidas * 100 + Mathf.Max(0, tiempoLimiteNivel - tiempoEmpleado);
        saltoPendiente = false;
        fisica.linearVelocity = Vector2.zero;

        controlDatos.GuardarResultado(true, puntuacion);
        SceneManager.LoadScene("FinNivel");
    }

}