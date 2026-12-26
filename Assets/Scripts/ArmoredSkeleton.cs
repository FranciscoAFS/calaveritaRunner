
using UnityEngine;

public class ArmoredSkeleton : MonoBehaviour
{
    [Header("Resistencia")]
    [SerializeField] private int impactosNecesarios = 3;

    [Header("Movimiento")]
    [SerializeField] private float velocidadBase = 1.5f;
    [SerializeField] private float limiteIzquierdo = -12f;
    private EfectoDanioEnemigo efectoDanio;

    private int impactosRecibidos = 0;
    private bool eliminado = false;

    public void RecibirDisparo()
    {
        if (eliminado)
            return;
            
        if (efectoDanio == null)
            efectoDanio = GetComponent<EfectoDanioEnemigo>();

        if (efectoDanio != null)
            efectoDanio.MostrarDanio();

        impactosRecibidos++;

        int vidaRestante = impactosNecesarios - impactosRecibidos;

        Debug.Log(
            "Calaca blindada recibió un disparo. " +
            "Impactos restantes: " + Mathf.Max(vidaRestante, 0)
        );

        if (impactosRecibidos >= impactosNecesarios)
        {
            eliminado = true;

            if (GameManager.Instancia != null)
                GameManager.Instancia.RegistrarEnemigoEliminado();

            Debug.Log("¡Calaca blindada destruida!");
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (GameManager.juegoTerminado || eliminado)
            return;

        // La calaca siempre se mueve a la misma velocidad.
        transform.Translate(
            Vector3.left * velocidadBase * Time.deltaTime,
            Space.World
        );

        if (transform.position.x < limiteIzquierdo)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (eliminado || !other.CompareTag("Jugador"))
            return;

        PlayerHealth salud = other.GetComponent<PlayerHealth>();

        if (salud != null)
            salud.RecibirDanio();

        eliminado = true;
        Debug.Log("La calaca blindada golpeó al jugador.");

        Destroy(gameObject);
    }
}
