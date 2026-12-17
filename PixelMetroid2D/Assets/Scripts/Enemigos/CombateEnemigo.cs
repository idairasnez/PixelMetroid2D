using UnityEngine;

// Lógica común de contacto entre el jugador y un enemigo (cangrejo y pulpo).
// - Si el jugador cae sobre la cabeza del enemigo: el enemigo muere y el jugador rebota.
// - Si el contacto es lateral o desde abajo: el jugador pierde una vida y reaparece.
public static class CombateEnemigo
{
    // Devuelve true si el enemigo ha sido derrotado.
    public static bool ResolverContacto(Collision2D collision, Collider2D colliderEnemigo,
                                        bool sePuedeAplastar, float fuerzaRebote, int puntos)
    {
        if (!collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            Debug.LogError("El objeto Player necesita MovimientoJugador en la raiz");
            return false;
        }

        if (sePuedeAplastar && JugadorEstaEncima(collision.collider, colliderEnemigo))
        {
            jugador.Rebotar(fuerzaRebote);
            jugador.IncrementarPuntos(puntos);
            return true;
        }

        jugador.ReaparecerJugador();
        jugador.Quitarvidas();
        return false;
    }

    // El jugador está "encima" si sus pies quedan por encima de la mitad superior del enemigo.
    public static bool JugadorEstaEncima(Collider2D colliderJugador, Collider2D colliderEnemigo)
    {
        float piesJugador = colliderJugador.bounds.min.y;
        float umbral = colliderEnemigo.bounds.center.y + colliderEnemigo.bounds.extents.y * 0.5f;
        return piesJugador >= umbral;
    }

    // Efecto sencillo de muerte: se aplasta y desaparece.
    public static void Morir(MonoBehaviour enemigo, float segundosHastaDestruir = 0.25f)
    {
        foreach (Collider2D c in enemigo.GetComponentsInChildren<Collider2D>())
            c.enabled = false;

        Transform t = enemigo.transform;
        t.localScale = new Vector3(t.localScale.x, t.localScale.y * 0.3f, t.localScale.z);

        enemigo.enabled = false;
        Object.Destroy(enemigo.gameObject, segundosHastaDestruir);
    }
}
