using TMPro;
using UnityEngine;

public class ControlFinNivel : MonoBehaviour
{
    [SerializeField] private TMP_Text mensajeFinal;
    [SerializeField] private TMP_Text subtitulo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(mensajeFinal==null || subtitulo==null)
        {
            Debug.LogError("Asigna los TextMeshPro de Mensaje Final y Subtitulo");
            return;
        }

        ControlDatos datosJuego = ControlDatos.Instancia;
        if (datosJuego == null)
        {
            Debug.LogError("No hay ControlDatos: empieza la partida desde el menú");
            return;
        }

        if (datosJuego.HaGanado)
        {
            subtitulo.text = "¡Has ganado!";
            mensajeFinal.text = "Puntuacion obtenida: " + datosJuego.Puntuacion;
        }
        else
        {
            subtitulo.text = "¡Has perdido!";
            mensajeFinal.text = "Lo siento, te has quedado sin vidas o sin tiempo.";
        }
    }


}
