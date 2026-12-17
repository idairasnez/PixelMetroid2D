using UnityEngine;

// Interfaz común para las plataformas que se mueven (PlataformaMovil, AscensorConParadas).
// El jugador la usa para "ir montado" en la plataforma y no resbalarse.
public interface IPlataformaMovil
{
    Vector2 Velocidad { get; }
}
