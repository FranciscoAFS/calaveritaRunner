using UnityEngine;

public class ChaserEnemy : MonoBehaviour
{
    [Header("Persecución")]
    [SerializeField] private float velocidadPersecucion = 3f;
    [SerializeField] private float velocidadMaximaPersecucion = 8f;

    [Header("Movimiento después de ser superado")]
    [SerializeField] private float velocidadAvance = 5f;
    [SerializeField] private float margenAlturaJugador = 0.5f;

    [Header("Parry")]
    [SerializeField] private float distanciaParry = 1.5f;
    [SerializeField] private SpriteRenderer spriteFantasma;
    [SerializeField] private SpriteRenderer contornoParry;
    [SerializeField] private Color colorContorno = new Color(1f, 0.2f, 0.85f, 1f);
    [SerializeField] private GameObject efectoParryPrefab;

    [Header("Sonido de Parry")]
    [SerializeField] private AudioClip sonidoParry;
    [SerializeField, Range(0f, 1f)] private float volumenParry = 0.8f;

    private Transform jugador;
    private PlayerRunner playerRunner;
    private bool eliminado = false;
    private bool perseguirJugador = true;


    private void Start()
    {
        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Jugador");

        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            playerRunner = objetoJugador.GetComponent<PlayerRunner>();
        }

        if (spriteFantasma == null)
            spriteFantasma = GetComponent<SpriteRenderer>();

        if (contornoParry != null)
        {
            contornoParry.color = colorContorno;
            contornoParry.enabled = false;
        }
    }

    private void Update()
    {
        if (GameManager.juegoTerminado || eliminado)
        {
            ActualizarContorno(false);
            return;
        }

        float multiplicador = GameManager.Instancia != null
            ? GameManager.Instancia.MultiplicadorVelocidad
            : 1f;

        if (perseguirJugador && jugador != null)
        {
            if (transform.position.x < jugador.position.x &&
                jugador.position.y >
                transform.position.y + margenAlturaJugador)
            {
                perseguirJugador = false;
            }
        }

        if (perseguirJugador && jugador != null)
        {
            float velocidadActual = Mathf.Min(
                velocidadPersecucion * multiplicador,
                velocidadMaximaPersecucion
            );

            transform.position = Vector2.MoveTowards(
                transform.position,
                jugador.position,
                velocidadActual * Time.deltaTime
            );
        }
        else
        {
            float velocidadActual = velocidadAvance * multiplicador;

            transform.Translate(
                Vector3.left * velocidadActual * Time.deltaTime,
                Space.World
            );

            if (transform.position.x < -12f)
            {
                Destroy(gameObject);
                return;
            }
        }

        ActualizarContorno(
            PuedeRecibirParry()
        );
    }

    private bool PuedeRecibirParry()
    {
        if (jugador == null || playerRunner == null || eliminado)
            return false;

        if (!playerRunner.PuedeHacerParry)
            return false;

        float distancia = Vector2.Distance(
            transform.position,
            jugador.position
        );

        return distancia <= distanciaParry;
    }

    private void ActualizarContorno(bool mostrar)
    {
        if (contornoParry == null)
            return;

        // Sincronizar el sprite por si el fantasma está animado.
        if (spriteFantasma != null)
        {
            contornoParry.sprite = spriteFantasma.sprite;
            contornoParry.flipX = spriteFantasma.flipX;
            contornoParry.flipY = spriteFantasma.flipY;
            contornoParry.color = colorContorno;
        }

        contornoParry.enabled = mostrar;
    }

    public bool IntentarParry()
    {
        if (!PuedeRecibirParry())
            return false;

        eliminado = true;
        ActualizarContorno(false);

        if (sonidoParry != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoParry,
                transform.position,
                volumenParry
            );
        }

        // Crear el efecto rosa en la posición del fantasma.
        if (efectoParryPrefab != null)
        {
            GameObject efecto = Instantiate(
                efectoParryPrefab,
                transform.position,
                Quaternion.identity
            );

            ParticleSystem particulas =
                efecto.GetComponent<ParticleSystem>();

            if (particulas != null)
                particulas.Play();
        }

        Destroy(gameObject);
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (eliminado)
            return;

        if (!other.CompareTag("Jugador"))
            return;

        PlayerHealth salud = other.GetComponent<PlayerHealth>();

        if (salud != null)
            salud.RecibirDanio();

        eliminado = true;
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (contornoParry != null)
            contornoParry.enabled = false;
    }
}
