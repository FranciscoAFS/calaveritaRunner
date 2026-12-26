
using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    private void Update()
    {
        if (GameManager.juegoTerminado)
            return;

        if (GameManager.Instancia == null)
            return;

        float velocidad = GameManager.Instancia.Velocidad;

        transform.Translate(
            Vector3.left * velocidad * Time.deltaTime
        );

        if (transform.position.x < -12f)
        {
            Destroy(gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Jugador"))
            return;

        PlayerHealth salud =
            other.GetComponent<PlayerHealth>();

        if (salud != null)
        {
            salud.RecibirDanio();
        }


        Destroy(gameObject);
    }

}
