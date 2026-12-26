
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseManager : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject panelBotones;
    [SerializeField] private GameObject panelControles;
    [SerializeField] private GameObject panelGameOver;
    [Header("Estadísticas de Game Over")]
    [SerializeField] private TMP_Text textoPuntosFinales;
    [SerializeField] private TMP_Text textoTiempoFinal;

    [Header("Sonido Game Over")]
    [SerializeField] private AudioClip sonidoGameOver;
    [SerializeField, Range(0f, 1f)] private float volumenGameOver = 0.8f;

    [Header("Escena del menú principal")]
    [SerializeField] private string nombreEscenaMenu = "MenuPrincipal";
    private bool pausado = false;


    private void Awake()
    {
        // Evitar que la escena comience pausada.
        Time.timeScale = 1f;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (panelControles != null)
            panelControles.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pausado)
            {
                Pausar();
            }
            else if (panelControles != null &&
                     panelControles.activeSelf)
            {
                OcultarControles();
            }
            else
            {
                Continuar();
            }
        }
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        if (panelBotones != null)
            panelBotones.SetActive(true);

        if (panelControles != null)
            panelControles.SetActive(false);
    }

    public void Continuar()
    {
        pausado = false;
        Time.timeScale = 1f;

        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        pausado = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MostrarControles()
    {
        if (panelBotones != null)
            panelBotones.SetActive(false);

        if (panelControles != null)
            panelControles.SetActive(true);
    }

    public void OcultarControles()
    {
        if (panelControles != null)
            panelControles.SetActive(false);

        if (panelBotones != null)
            panelBotones.SetActive(true);
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f;
        pausado = false;

        SceneManager.LoadScene(nombreEscenaMenu);
    }

    private void OnDisable()
    {
        // Evitar que el juego quede congelado al desactivar
        // el objeto que controla la pausa.
        Time.timeScale = 1f;
    }

    public void MostrarGameOver()
    {
        pausado = true;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (panelControles != null)
            panelControles.SetActive(false);

        if (panelGameOver != null)
            panelGameOver.SetActive(true);
        else
            Debug.LogWarning("No se asignó PanelGameOver en PauseManager.");

        // Obtener las estadísticas finales.
        if (GameManager.Instancia != null)
        {
            if (textoPuntosFinales != null)
            {
                textoPuntosFinales.text = "PUNTOS: "
                    + GameManager.Instancia.Puntos.ToString("D6");
            }

            if (textoTiempoFinal != null)
            {
                int totalSegundos = Mathf.FloorToInt(
                    GameManager.Instancia.TiempoSupervivencia
                );

                int minutos = totalSegundos / 60;
                int segundos = totalSegundos % 60;

                textoTiempoFinal.text = "TIEMPO: "
                    + minutos.ToString("D2") + ":"
                    + segundos.ToString("D2");
            }
        }

        if (sonidoGameOver != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoGameOver,
                Camera.main != null
                    ? Camera.main.transform.position
                    : Vector3.zero,
                volumenGameOver
            );
        }

        Time.timeScale = 0f;
    }
}
