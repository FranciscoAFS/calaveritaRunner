
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float velocidadCaida = 7f;

    private void Update()
    {
        if (GameManager.juegoTerminado)
            return;

        float multiplicador = GameManager.Instancia != null
            ? GameManager.Instancia.MultiplicadorVelocidad
            : 1f;

        float velocidadActual = velocidadCaida * multiplicador;

        transform.Translate(
            Vector3.down * velocidadActual * Time.deltaTime
        );

        if (transform.position.y < -8f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Jugador"))
        {
            PlayerHealth salud =
                other.GetComponent<PlayerHealth>();

            if (salud != null)
            {
                salud.RecibirDanio();
            }
            else
            {
                Debug.LogWarning(
                    "El jugador no tiene el componente PlayerHealth."
                );
            }

            Destroy(gameObject);
        }
    }
}
