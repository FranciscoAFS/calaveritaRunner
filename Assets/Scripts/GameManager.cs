
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }
    public static bool juegoTerminado = false;

    [Header("Dificultad")]
    [SerializeField] private float velocidadInicial = 6f;
    [SerializeField] private float incrementoVelocidad = 0.15f;
    [SerializeField] private float velocidadMaxima = 14f;

    [Header("Vidas")]
    [SerializeField] private int vidasIniciales = 3;

    [Header("Puntuación")]
    [SerializeField] private float puntosPorSegundo = 10f;
    [SerializeField] private int puntosPorEnemigo = 25;
    [SerializeField] private int puntosPorParry = 50;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoPuntos;
    [SerializeField] private TMP_Text textoTiempo;
    [SerializeField] private TMP_Text textoRecord;
    [SerializeField] private GameObject panelGameOver;

    [Header("Interfaz de vidas")]
    [SerializeField] private UnityEngine.UI.Image[] corazones;

    [Header("Música de fondo")]
    [SerializeField] private AudioSource fuenteMusica;
    [SerializeField, Range(0f, 1f)] private float volumenMusica = 0.35f;

    private float velocidad;
    private float puntos;
    private float tiempoSupervivencia;
    private int record;
    private int vidas;

    public float Velocidad => velocidad;

    public float MultiplicadorVelocidad =>
        velocidadInicial > 0 ? velocidad / velocidadInicial : 1f;

    public float TiempoSupervivencia => tiempoSupervivencia;
    public int Vidas => vidas;
    public int Puntos => Mathf.FloorToInt(puntos);

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        juegoTerminado = false;
        Time.timeScale = 1f;

        if (fuenteMusica != null)
        {
            fuenteMusica.loop = true;
            fuenteMusica.volume = volumenMusica;
            fuenteMusica.playOnAwake = false;
            fuenteMusica.Stop();
            fuenteMusica.Play();
        }

        velocidad = velocidadInicial;
        vidas = vidasIniciales;
        ActualizarCorazones();
        record = PlayerPrefs.GetInt("RecordRunner", 0);

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        Debug.Log("Juego iniciado. Vidas: " + vidas);
    }

    private void Update()
    {
        if (juegoTerminado)
        {
            if (Input.GetKeyDown(KeyCode.R))
                Reiniciar();

            return;
        }

        tiempoSupervivencia += Time.deltaTime;

        velocidad = Mathf.Min(
            velocidadInicial + incrementoVelocidad * tiempoSupervivencia,
            velocidadMaxima
        );

        puntos += puntosPorSegundo * Time.deltaTime;

        ActualizarTextos();
    }

    public void RecibirDanio()
    {
        if (juegoTerminado)
            return;

        vidas--;
        ActualizarCorazones();

        Debug.Log("¡Daño recibido! Vidas restantes: " + vidas);

        if (vidas <= 0)
            GameOver();
    }

    public void SumarPuntos(int cantidad, string motivo)
    {
        if (juegoTerminado || cantidad <= 0)
            return;

        puntos += cantidad;
        Debug.Log("+" + cantidad + " puntos por " + motivo
            + ". Total: " + Mathf.FloorToInt(puntos));

        ActualizarTextos();
    }

    public void RegistrarEnemigoEliminado()
    {
        SumarPuntos(puntosPorEnemigo, "eliminar un enemigo");
    }

    public void RegistrarParryExitoso()
    {
        SumarPuntos(puntosPorParry, "Parry exitoso");
    }

    private void ActualizarTextos()
    {
        if (textoPuntos != null)
            textoPuntos.text = "PUNTOS: " + Mathf.FloorToInt(puntos)
                .ToString("D6");

        if (textoTiempo != null)
        {
            int segundosTotales = Mathf.FloorToInt(tiempoSupervivencia);
            int minutos = segundosTotales / 60;
            int segundos = segundosTotales % 60;

            textoTiempo.text = "TIEMPO: "
                + minutos.ToString("D2") + ":"
                + segundos.ToString("D2");
        }

        if (textoRecord != null)
            textoRecord.text = "Récord: " + record;
    }

    public void GameOver()
    {
        if (juegoTerminado)
            return;

        juegoTerminado = true;

        if (fuenteMusica != null)
        {
            fuenteMusica.Stop();
        }

        int puntuacion = Mathf.FloorToInt(puntos);

        if (puntuacion > record)
        {
            record = puntuacion;
            PlayerPrefs.SetInt("RecordRunner", record);
            PlayerPrefs.Save();
        }

        Debug.Log("GAME OVER. Puntuación final: " + puntuacion);
        Debug.Log("Récord: " + record);
        Debug.Log("Presiona R para reiniciar.");

        if (textoRecord != null)
            textoRecord.text = "Récord: " + record;

        PauseManager pauseManager = FindObjectOfType<PauseManager>();

        if (pauseManager != null)
        {
            pauseManager.MostrarGameOver();
        }
        else if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
        }
    }

    public void Reiniciar()
    {
        juegoTerminado = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void ActualizarCorazones()
    {
        if (corazones == null)
            return;

        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] == null)
                continue;

            corazones[i].color = i < vidas
                ? Color.white
                : Color.gray;
        }
    }

}
