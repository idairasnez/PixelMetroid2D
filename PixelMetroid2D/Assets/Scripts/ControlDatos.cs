using UnityEngine;

public class ControlDatos : MonoBehaviour
{
    public static ControlDatos Instancia { get; private set; }

    private int puntuacion;
    private bool haGanado;

    public int Puntuacion => puntuacion; //esto es como un getter
    public bool HaGanado => haGanado;


    private void Awake()
    {
        if (Instancia !=null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ReiniciarPartida()
    {
        puntuacion = 0;
        haGanado = false;

    }

    public void GuardarResultado(bool gano, int puntos)
    {
        haGanado = gano;
        puntuacion = gano ? puntos : 0;
    }

}
