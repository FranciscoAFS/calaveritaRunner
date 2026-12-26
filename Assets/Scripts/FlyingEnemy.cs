
using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float limiteIzquierdo = -12f;
    [SerializeField] private float limiteDerecho = 12f;

    [Header("Ataque")]
    [SerializeField] private GameObject proyectilPrefab;
    [SerializeField] private float distanciaParaDisparar = 1f;
    [SerializeField] private bool apuntarAlJugador = true;

    private EfectoDanioEnemigo efectoDanio;

    private Transform jugador;
    private bool yaDisparo = false;
    private float direccion;

    private void Start()
    {
        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Jugador");

        if (objetoJugador != null)
            jugador = objetoJugador.transform;

        // Si aparece a la izquierda, se mueve a la derecha.
        // Si aparece a la derecha, se mueve a la izquierda.
        direccion = transform.position.x < 0f ? 1f : -1f;
    }

    private void Update()
    {
        if (GameManager.juegoTerminado)
            return;

        float velocidadJuego = GameManager.Instancia != null
            ? GameManager.Instancia.Velocidad
            : velocidad;

        transform.Translate(
            Vector3.right * direccion * velocidadJuego * Time.deltaTime,
            Space.World
        );

        if (jugador != null && !yaDisparo)
        {
            float distanciaX = Mathf.Abs(
                transform.position.x - jugador.position.x
            );

            if (distanciaX <= distanciaParaDisparar)
            {
                SoltarProyectil();
                yaDisparo = true;
            }
        }

        // Destruirlo cuando salga por cualquiera de los dos lados.
        if (transform.position.x < limiteIzquierdo ||
            transform.position.x > limiteDerecho)
        {
            Destroy(gameObject);
        }
    }

    public void RecibirDisparo()
{
    EfectoDanioEnemigo efecto =
        GetComponent<EfectoDanioEnemigo>();

    if (efecto != null)
        efecto.MostrarDanio();
}

    private void SoltarProyectil()
    {
        if (proyectilPrefab == null)
            return;

        float posicionX = apuntarAlJugador && jugador != null
            ? jugador.position.x
            : transform.position.x;

        Vector3 posicionProyectil = new Vector3(
            posicionX,
            transform.position.y - 0.5f,
            0f
        );

        Instantiate(
            proyectilPrefab,
            posicionProyectil,
            Quaternion.identity
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Jugador"))
        {
            if (GameManager.Instancia != null)
                GameManager.Instancia.GameOver();
        }
    }
}
