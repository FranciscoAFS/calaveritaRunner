
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float velocidad = 14f;
    [SerializeField] private float tiempoVida = 3f;

    private Vector2 direccion = Vector2.right;

    [Header("Sonido de impacto")]
    [SerializeField] private AudioClip sonidoImpactoEnemigo;
    [SerializeField, Range(0f, 1f)] private float volumenImpacto = 0.8f;


    private void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    public void ConfigurarDireccion(Vector2 nuevaDireccion)
    {
        direccion = nuevaDireccion.normalized;

        if (direccion.sqrMagnitude > 0f)
        {
            float angulo = Mathf.Atan2(
                direccion.y,
                direccion.x
            ) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(
                0f, 0f, angulo
            );
        }
    }

    private void Update()
    {
        if (GameManager.juegoTerminado)
            return;

        transform.position +=
            (Vector3)(direccion * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Jugador"))
            return;

        if (otro.CompareTag("Destructible"))
        {
            Destroy(otro.gameObject);
            Destroy(gameObject);
            return;
        }

        if (!otro.CompareTag("EnemigoDisparable") &&
    !otro.transform.root.CompareTag("EnemigoDisparable"))
        {
            return;
        }

        if (sonidoImpactoEnemigo != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoImpactoEnemigo,
                otro.transform.position,
                volumenImpacto
            );
        }

        // Buscar componentes también en los padres del collider.
        ArmoredSkeleton blindado =
            otro.GetComponentInParent<ArmoredSkeleton>();

        ExplosivePumpkin calabaza =
            otro.GetComponentInParent<ExplosivePumpkin>();

        FlyingEnemy volador =
            otro.GetComponentInParent<FlyingEnemy>();

        EfectoDanioEnemigo efecto =
            otro.GetComponentInParent<EfectoDanioEnemigo>();

        if (blindado != null)
        {
            blindado.RecibirDisparo();
        }
        else if (calabaza != null)
        {
            calabaza.RecibirDisparo();
        }
        else if (volador != null)
        {
            if (efecto != null)
                efecto.MostrarDanio();

            // El volador muestra el daño, pero no se destruye
            // porque aquí no hemos definido su resistencia.
        }
        else
        {
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia
                    .RegistrarEnemigoEliminado();
            }

            Destroy(otro.gameObject);
        }

        Destroy(gameObject);
    }
}
