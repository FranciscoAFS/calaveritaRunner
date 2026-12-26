
using UnityEngine;
using TMPro;

public class PlayerRunner : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadMovimiento = 7f;
    [SerializeField] private float fuerzaSalto = 8f;
    [SerializeField] private float fuerzaReboteParry = 5f;

    [Header("Límites horizontales")]
    [SerializeField] private float limiteIzquierdo = -8f;
    [SerializeField] private float limiteDerecho = 8f;

    [Header("Disparos")]
    [SerializeField] private GameObject balaPrefab;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float distanciaSalidaBala = 0.6f;
    [SerializeField] private int municionInicial = 6;
    [SerializeField] private int municionMaxima = 10;
    [SerializeField] private TMP_Text textoMunicion;

    [Header("Munición visual")]
    [SerializeField] private UnityEngine.UI.Image[] balasVisuales;
    [SerializeField] private Color balaActiva = Color.white;
    [SerializeField] private Color balaGastada = Color.gray;

    [SerializeField] private AudioClip sonidoDisparo;
    [SerializeField, Range(0f, 1f)] private float volumenDisparo = 0.8f;

    [Header("Recarga automática")]
    [SerializeField] private float segundosPorBala = 5f;

    [Header("Animaciones")]
    [SerializeField] private Animator animator;

    [Header("Sonido de salto")]
    [SerializeField] private AudioClip sonidoSalto;
    [SerializeField, Range(0f, 1f)] private float volumenSalto = 0.7f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public bool PuedeHacerParry => !enSuelo && !GameManager.juegoTerminado;
    private bool enSuelo = false;
    private float movimientoHorizontal;
    private int direccionMirada = 1;
    private int municionActual;
    private float temporizadorRecarga;

    private bool animacionAccionActiva = false;
    private float tiempoAnimacionAccion = 0f;

    private static readonly int VelocidadXHash =
        Animator.StringToHash("VelocidadX");

    private static readonly int EnSueloHash =
        Animator.StringToHash("EnSuelo");

    private static readonly int SaltarHash =
        Animator.StringToHash("Saltar");

    private static readonly int ParryHash =
        Animator.StringToHash("Parry");

    private static readonly int DanioHash =
        Animator.StringToHash("Danio");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (animator == null)
            animator = GetComponent<Animator>();

        municionMaxima = Mathf.Max(1, municionMaxima);

        municionInicial = Mathf.Clamp(
            municionInicial, 0, municionMaxima
        );

        municionActual = municionInicial;
        temporizadorRecarga = 0f;

        ActualizarTextoMunicion();
        ActualizarBalasVisuales();
    }

    private void Update()
    {
        if (GameManager.juegoTerminado)
        {
            movimientoHorizontal = 0f;
            ActualizarAnimaciones();
            return;
        }

        ActualizarRecarga();

        movimientoHorizontal = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
        {
            movimientoHorizontal = -1f;
        }

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
        {
            movimientoHorizontal = 1f;
        }

        // Recordar hacia dónde mira el jugador.
        if (movimientoHorizontal != 0f)
        {
            direccionMirada =
                movimientoHorizontal > 0f ? 1 : -1;

            if (spriteRenderer != null)
                spriteRenderer.flipX = direccionMirada < 0;
        }

        // Saltar o intentar Parry con Espacio.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (enSuelo)
            {
                Saltar(fuerzaSalto);
            }
            else
            {
                IntentarParry();
            }
        }

        // Saltar con Flecha arriba.
        if (Input.GetKeyDown(KeyCode.UpArrow) && enSuelo)
        {
            Saltar(fuerzaSalto);
        }

        // Disparar con J.
        if (Input.GetKeyDown(KeyCode.J))
        {
            Disparar();
        }

        ActualizarAnimaciones();
    }

    private void ActualizarAnimaciones()
    {
        if (animator == null)
            return;

        animator.SetFloat(
            VelocidadXHash,
            Mathf.Abs(movimientoHorizontal)
        );

        animator.SetBool(EnSueloHash, enSuelo);

        // Evitar que caminar interrumpa una animación de acción.
        if (animacionAccionActiva)
        {
            tiempoAnimacionAccion -= Time.deltaTime;

            if (tiempoAnimacionAccion <= 0f)
                animacionAccionActiva = false;
        }
    }

    private void ReproducirAnimacionAccion(
     int triggerHash,
     float duracion
 )
    {
        if (animator == null)
            return;

        // Comprobar que los parámetros existan antes de usarlos.
        if (TieneParametro("Saltar", AnimatorControllerParameterType.Trigger))
            animator.ResetTrigger(SaltarHash);

        if (TieneParametro("Parry", AnimatorControllerParameterType.Trigger))
            animator.ResetTrigger(ParryHash);

        if (TieneParametro("Danio", AnimatorControllerParameterType.Trigger))
            animator.ResetTrigger(DanioHash);

        animator.SetTrigger(triggerHash);

        animacionAccionActiva = true;
        tiempoAnimacionAccion = duracion;
    }

    private bool TieneParametro(
        string nombre,
        AnimatorControllerParameterType tipo
    )
    {
        if (animator == null)
            return false;

        foreach (AnimatorControllerParameter parametro in animator.parameters)
        {
            if (parametro.name == nombre && parametro.type == tipo)
                return true;
        }

        Debug.LogWarning(
            "Falta el parámetro '" + nombre +
            "' o tiene un tipo incorrecto en el Animator.",
            animator
        );

        return false;
    }

    private void ActualizarRecarga()
    {
        if (municionActual >= municionMaxima)
        {
            temporizadorRecarga = 0f;
            return;
        }

        if (segundosPorBala <= 0f)
        {
            municionActual = municionMaxima;
            temporizadorRecarga = 0f;
            ActualizarTextoMunicion();
            ActualizarBalasVisuales();
            return;
        }

        temporizadorRecarga += Time.deltaTime;

        if (temporizadorRecarga >= segundosPorBala)
        {
            municionActual++;

            temporizadorRecarga -= segundosPorBala;

            ActualizarTextoMunicion();
            ActualizarBalasVisuales();

            if (municionActual >= municionMaxima)
            {
                municionActual = municionMaxima;
                temporizadorRecarga = 0f;
            }
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.juegoTerminado)
            return;

        rb.linearVelocity = new Vector2(
            movimientoHorizontal * velocidadMovimiento,
            rb.linearVelocity.y
        );

        Vector2 posicion = rb.position;

        posicion.x = Mathf.Clamp(
            posicion.x,
            limiteIzquierdo,
            limiteDerecho
        );

        rb.position = posicion;
    }

    private void Saltar(float fuerza)
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            0f
        );

        rb.AddForce(
            Vector2.up * fuerza,
            ForceMode2D.Impulse
        );

        enSuelo = false;

        if (sonidoSalto != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoSalto,
                transform.position,
                volumenSalto
            );
        }

        ReproducirAnimacionAccion(SaltarHash, 0.35f);
    }

    private void IntentarParry()
    {
        ChaserEnemy[] enemigos =
            FindObjectsByType<ChaserEnemy>(
                FindObjectsSortMode.None
            );

        foreach (ChaserEnemy enemigo in enemigos)
        {
            if (enemigo != null && enemigo.IntentarParry())
            {
                if (GameManager.Instancia != null)
                {
                    GameManager.Instancia.RegistrarParryExitoso();
                }

                // Recuperar hasta dos balas por cada Parry exitoso.
                municionActual = Mathf.Min(
                    municionActual + 2,
                    municionMaxima
                );

                if (municionActual >= municionMaxima)
                    temporizadorRecarga = 0f;

                ActualizarTextoMunicion();
                ActualizarBalasVisuales();

                // Reiniciar el impulso vertical para encadenar Parrys.
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    0f
                );

                rb.AddForce(
                    Vector2.up * fuerzaReboteParry,
                    ForceMode2D.Impulse
                );

                enSuelo = false;

                ReproducirAnimacionAccion(ParryHash, 0.3f);

                return;
            }
        }
    }

    private void Disparar()
    {
        if (municionActual <= 0)
            return;

        if (balaPrefab == null || puntoDisparo == null)
        {
            Debug.LogWarning(
                "Asigna Bala Prefab y Punto Disparo en PlayerRunner."
            );
            return;
        }

        // Dirección horizontal predeterminada.
        Vector2 direccionDisparo =
            new Vector2(direccionMirada, 0f);

        bool arriba = Input.GetKey(KeyCode.W);
        bool abajo = Input.GetKey(KeyCode.S);
        bool izquierda = Input.GetKey(KeyCode.A);
        bool derecha = Input.GetKey(KeyCode.D);

        // Disparo vertical o diagonal con W/S.
        if (arriba || abajo)
        {
            float vertical = arriba && !abajo ? 1f : -1f;
            float horizontal = 0f;

            if (izquierda && !derecha)
                horizontal = -1f;
            else if (derecha && !izquierda)
                horizontal = 1f;

            direccionDisparo = new Vector2(
                horizontal,
                vertical
            ).normalized;
        }

        Vector3 posicionBala = puntoDisparo.position;

        posicionBala += (Vector3)(
            direccionDisparo * distanciaSalidaBala
        );

        GameObject nuevaBala = Instantiate(
            balaPrefab,
            posicionBala,
            Quaternion.identity
        );

        Bullet bala = nuevaBala.GetComponent<Bullet>();

        if (bala != null)
        {
            bala.ConfigurarDireccion(direccionDisparo);

            if (sonidoDisparo != null)
            {
                AudioSource.PlayClipAtPoint(
                    sonidoDisparo,
                    transform.position,
                    volumenDisparo
                );
            }

            municionActual--;

            // La recarga empieza desde cero al gastar una bala.
            temporizadorRecarga = 0f;

            ActualizarTextoMunicion();
            ActualizarBalasVisuales();
        }
        else
        {
            Debug.LogWarning(
                "El prefab de la bala no tiene el componente Bullet."
            );

            Destroy(nuevaBala);
        }
    }

    private void ActualizarTextoMunicion()
    {
        if (textoMunicion != null)
        {
            textoMunicion.text =
                "Balas: " + municionActual + "/" + municionMaxima;
        }
    }

    private void ActualizarBalasVisuales()
    {
        if (balasVisuales == null)
            return;

        for (int i = 0; i < balasVisuales.Length; i++)
        {
            if (balasVisuales[i] == null)
                continue;

            balasVisuales[i].color =
                i < municionActual ? balaActiva : balaGastada;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
            enSuelo = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
            enSuelo = false;
    }

    public void EliminarTodosLosEnemigos()
    {
        GameObject[] enemigosDisparables =
            GameObject.FindGameObjectsWithTag("EnemigoDisparable");

        foreach (GameObject enemigo in enemigosDisparables)
        {
            if (enemigo != null)
                Destroy(enemigo);
        }

        ChaserEnemy[] perseguidores =
            FindObjectsByType<ChaserEnemy>(FindObjectsSortMode.None);

        foreach (ChaserEnemy perseguidor in perseguidores)
        {
            if (perseguidor != null)
                Destroy(perseguidor.gameObject);
        }

        Debug.Log("¡Daño recibido! Todos los enemigos fueron eliminados.");
    }

    public void RecibirDanio()
    {
        if (GameManager.juegoTerminado)
            return;

        ReproducirAnimacionAccion(DanioHash, 0.4f);

        EliminarTodosLosEnemigos();

        Debug.Log("El jugador recibió daño.");
    }
}
