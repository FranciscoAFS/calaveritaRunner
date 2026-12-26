
using System.Collections;
using UnityEngine;

public class ExplosivePumpkin : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadBase = 1.5f;
    [SerializeField] private float limiteIzquierdo = -12f;

    [Header("Animación")]
    [SerializeField] private GameObject visualCalabaza;
    [SerializeField] private Animator animator;
    [SerializeField] private string animacionCaminar = "calabaza_walk";

    [Header("Explosión")]
    [SerializeField] private float tiempoAntesDeExplotar = 1.2f;
    [SerializeField] private float radioExplosion = 2f;
    [SerializeField] private GameObject efectoExplosion;
    [SerializeField] private float duracionExplosion = 0.8f;

    [Header("Sonido de explosión")]
    [SerializeField] private AudioClip sonidoExplosion;
    [SerializeField, Range(0f, 1f)] private float volumenExplosion = 1f;

    private EfectoDanioEnemigo efectoDanio;

    private bool cuentaIniciada;
    private bool explotada;

    private void Awake()
    {
        if (visualCalabaza == null && transform.childCount > 0)
            visualCalabaza = transform.GetChild(0).gameObject;

        if (animator == null && visualCalabaza != null)
            animator = visualCalabaza.GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);
    }

    private void Start()
    {
        IniciarAnimacion();
    }

    private void IniciarAnimacion()
    {
        if (visualCalabaza != null && !visualCalabaza.activeSelf)
            visualCalabaza.SetActive(true);

        if (animator == null)
        {
            Debug.LogError(
                "No se encontró el Animator de la calabaza. " +
                "Asigna el componente en el Inspector.",
                this
            );
            return;
        }

        if (!animator.gameObject.activeInHierarchy)
        {
            Debug.LogError(
                "El Animator sigue inactivo. Comprueba que todos sus padres estén activos.",
                animator
            );
            return;
        }

        animator.enabled = true;

        animator.Play(animacionCaminar, 0, 0f);

        Debug.Log("Animación de calabaza iniciada.", animator);
    }


    public void RecibirDisparo()
    {
        if (cuentaIniciada || explotada)
            return;

        cuentaIniciada = true;

        if (efectoDanio == null)
            efectoDanio = GetComponentInChildren<EfectoDanioEnemigo>(true);

        if (efectoDanio != null)
        {
            efectoDanio.MostrarDanio();
        }
        else
        {
            Debug.LogWarning(
                "No se encontró EfectoDanioEnemigo en la calabaza.",
                this
            );
        }

        Debug.Log(
            "¡Calabaza activada! Explotará en " +
            tiempoAntesDeExplotar + " segundos."
        );

        StartCoroutine(CuentaRegresiva());
    }


    private IEnumerator CuentaRegresiva()
    {
        yield return new WaitForSeconds(tiempoAntesDeExplotar);

        if (!GameManager.juegoTerminado && !explotada)
            Explotar();
    }

    private void Update()
    {
        if (GameManager.juegoTerminado || explotada)
            return;

        transform.Translate(
            Vector3.left * velocidadBase * Time.deltaTime,
            Space.World
        );

        if (transform.position.x < limiteIzquierdo)
            Destroy(gameObject);
    }

    private void Explotar()
    {
        if (explotada)
            return;

        explotada = true;

        explotada = true;

        // Reproducir el sonido de la explosión.
        if (sonidoExplosion != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoExplosion,
                transform.position,
                volumenExplosion
            );
        }

        Debug.Log("¡BOOM! La calabaza explotó.");  

        Debug.Log("¡BOOM! La calabaza explotó.");

        Collider2D[] afectados = Physics2D.OverlapCircleAll(
            transform.position,
            radioExplosion
        );

        foreach (Collider2D afectado in afectados)
        {
            if (afectado == null || afectado.transform.root == transform.root)
                continue;

            if (afectado.CompareTag("Jugador"))
            {
                PlayerHealth salud =
                    afectado.GetComponent<PlayerHealth>();

                if (salud == null)
                    salud = afectado.GetComponentInParent<PlayerHealth>();

                if (salud != null)
                    salud.RecibirDanio();

                continue;
            }

            if (!afectado.CompareTag("EnemigoDisparable"))
                continue;

            ArmoredSkeleton blindado =
                afectado.GetComponentInParent<ArmoredSkeleton>();

            ExplosivePumpkin otraCalabaza =
                afectado.GetComponentInParent<ExplosivePumpkin>();

            if (blindado != null)
            {
                blindado.RecibirDisparo();
                blindado.RecibirDisparo();
                blindado.RecibirDisparo();
            }
            else if (otraCalabaza != null)
            {
                otraCalabaza.RecibirDisparo();
            }
            else
            {
                if (GameManager.Instancia != null)
                    GameManager.Instancia.RegistrarEnemigoEliminado();

                Destroy(afectado.gameObject);
            }
        }

        if (efectoExplosion != null)
        {
            GameObject explosion = Instantiate(
                efectoExplosion,
                transform.position,
                Quaternion.identity
            );

            // Evitar que el efecto desaparezca junto con la calabaza.
            explosion.transform.SetParent(null);

            // Destruir el efecto después de que termine su animación.
            Destroy(explosion, duracionExplosion);
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (explotada || !other.CompareTag("Jugador"))
            return;

        Debug.Log("¡El jugador tocó la calabaza!");

        PlayerHealth salud = other.GetComponent<PlayerHealth>();

        if (salud == null)
            salud = other.GetComponentInParent<PlayerHealth>();

        if (salud != null)
            salud.RecibirDanio();
        else
            Debug.LogWarning(
                "No se encontró PlayerHealth en el jugador ni en sus padres."
            );

        explotada = true;
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioExplosion);
    }
}
