using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Invulnerabilidad")]
    [SerializeField] private float duracionInvulnerabilidad = 1.5f;

    [Header("Efecto visual de daño")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorDanio = Color.red;
    [SerializeField] private float intervaloParpadeo = 0.12f;

    [Header("Sonido de daño")]
    [SerializeField] private AudioClip sonidoDanio;
    [SerializeField, Range(0f, 1f)] private float volumenDanio = 0.8f;

    [Header("Game Over")]
    [SerializeField] private PauseManager pauseManager;

    private bool invulnerable = false;
    private Color colorOriginal;

    public bool Invulnerable => invulnerable;

    private void Awake()
    {
        if (spriteJugador == null)
            spriteJugador = GetComponentInChildren<SpriteRenderer>();

        if (spriteJugador != null)
            colorOriginal = spriteJugador.color;

        if (pauseManager == null)
            pauseManager = FindObjectOfType<PauseManager>();
    }

    public void RecibirDanio()
    {
        PlayerRunner jugador = GetComponent<PlayerRunner>();

        if (invulnerable || GameManager.juegoTerminado)
            return;

        if (sonidoDanio != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoDanio,
                transform.position,
                volumenDanio
            );
        }

        if (GameManager.Instancia == null)
            return;

        if (jugador != null)
            jugador.EliminarTodosLosEnemigos();



        GameManager.Instancia.RecibirDanio();

        // Si se terminaron las vidas, mostrar Game Over.
        if (GameManager.juegoTerminado)
        {
            if (pauseManager != null)
                pauseManager.MostrarGameOver();
            else
                Debug.LogWarning("No se encontró PauseManager para mostrar Game Over.");

            return;
        }

        StartCoroutine(InvulnerabilidadTemporal());
    }

    private IEnumerator InvulnerabilidadTemporal()
    {
        invulnerable = true;

        float tiempoTranscurrido = 0f;
        bool mostrarRojo = true;

        while (tiempoTranscurrido < duracionInvulnerabilidad)
        {
            if (spriteJugador != null)
            {
                spriteJugador.color = mostrarRojo
                    ? colorDanio
                    : colorOriginal;
            }

            mostrarRojo = !mostrarRojo;

            yield return new WaitForSeconds(intervaloParpadeo);

            tiempoTranscurrido += intervaloParpadeo;
        }

        if (spriteJugador != null)
            spriteJugador.color = colorOriginal;

        invulnerable = false;
    }

    private void OnDisable()
    {
        if (spriteJugador != null)
            spriteJugador.color = colorOriginal;

        invulnerable = false;
    }
}
