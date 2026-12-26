
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject panelControles;

    [Header("Escena del juego")]
    [SerializeField] private string nombreEscenaJuego = "SampleScene";

    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void MostrarControles()
    {
        if (panelControles != null)
            panelControles.SetActive(true);
    }

    public void OcultarControles()
    {
        if (panelControles != null)
            panelControles.SetActive(false);
    }

    public void Salir()
    {
        Application.Quit();

        Debug.Log("Salida del juego solicitada.");
    }
}
