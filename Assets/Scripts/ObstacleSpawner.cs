
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs de enemigos")]
    [SerializeField] private GameObject enemigoTerrestre;
    [SerializeField] private GameObject enemigoVolador;
    [SerializeField] private GameObject enemigoPerseguidor;
    [SerializeField] private GameObject calacaBlindada;
    [SerializeField] private GameObject calabazaExplosiva;

    [Header("Posición de aparición")]
    [SerializeField] private float posicionX = 11f;
    [SerializeField] private float posicionYSuelo = -2.5f;
    [Header("Aparición del enemigo volador")]
    [SerializeField] private bool voladorDesdeAmbosLados = true;
    [SerializeField] private float posicionXIzquierda = -11f;
    
    [SerializeField] private float posicionYAire = 2f;
    [SerializeField] private float posicionYPerseguidor = 0f;

    [Header("Frecuencia fija de aparición")]
    [SerializeField] private float intervaloEntreApariciones = 0.85f;
    [SerializeField] private float esperaSiEstaLleno = 0.25f;

    [Header("Cantidad progresiva")]
    [SerializeField] private int enemigosIniciales = 8;
    [SerializeField] private int enemigosMaximos = 20;
    [SerializeField] private float segundosParaAumentarLimite = 20f;
    [SerializeField] private int aumentoPorEtapa = 2;

    [Header("Máximo simultáneo por tipo")]
    [SerializeField] private int maxTerrestres = 8;
    [SerializeField] private int maxPerseguidores = 5;
    [SerializeField] private int maxCalabazas = 5;
    [SerializeField] private int maxVoladores = 2;
    [SerializeField] private int maxCalacas = 1;

    private Transform jugador;

    private class EnemigoActivo
    {
        public GameObject objeto;
        public int tipo;
    }

    private readonly List<EnemigoActivo> enemigosActivos =
        new List<EnemigoActivo>();

    private void Start()
    {
        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Jugador");

        if (objetoJugador != null)
            jugador = objetoJugador.transform;

        if (enemigoTerrestre == null &&
            enemigoVolador == null &&
            enemigoPerseguidor == null &&
            calacaBlindada == null &&
            calabazaExplosiva == null)
        {
            Debug.LogWarning(
                "ObstacleSpawner: asigna al menos un prefab de enemigo."
            );

            enabled = false;
            return;
        }

        StartCoroutine(GenerarEnemigos());
    }

    private IEnumerator GenerarEnemigos()
    {
        while (!GameManager.juegoTerminado)
        {
            LimpiarEnemigosDestruidos();

            if (enemigosActivos.Count >= ObtenerLimiteActual())
            {
                yield return new WaitForSeconds(esperaSiEstaLleno);
                continue;
            }

            // Intervalo fijo: no aumenta la velocidad con el tiempo.
            yield return new WaitForSeconds(
                Mathf.Max(0.1f, intervaloEntreApariciones)
            );

            if (GameManager.juegoTerminado)
                yield break;

            LimpiarEnemigosDestruidos();

            if (enemigosActivos.Count < ObtenerLimiteActual())
            {
                GenerarUnEnemigo();
            }
        }
    }

    private int ObtenerEtapa()
    {
        float tiempo = GameManager.Instancia != null
            ? GameManager.Instancia.TiempoSupervivencia
            : 0f;

        if (segundosParaAumentarLimite <= 0f)
            return 0;

        return Mathf.FloorToInt(
            tiempo / segundosParaAumentarLimite
        );
    }

    private int ObtenerLimiteActual()
    {
        int limite = enemigosIniciales +
            ObtenerEtapa() * aumentoPorEtapa;

        return Mathf.Clamp(
            limite,
            1,
            Mathf.Max(1, enemigosMaximos)
        );
    }

    private int ContarTipo(int tipo)
    {
        int cantidad = 0;

        foreach (EnemigoActivo enemigo in enemigosActivos)
        {
            if (enemigo.objeto != null && enemigo.tipo == tipo)
                cantidad++;
        }

        return cantidad;
    }

    private int ObtenerMaximoTipo(int tipo)
    {
        switch (tipo)
        {
            case 0: return maxTerrestres;
            case 1: return maxVoladores;
            case 2: return maxPerseguidores;
            case 3: return maxCalacas;
            case 4: return maxCalabazas;
            default: return 0;
        }
    }

    private bool PuedeAparecer(int tipo, GameObject prefab)
    {
        return prefab != null &&
               ContarTipo(tipo) < ObtenerMaximoTipo(tipo);
    }

    private void AgregarOpcion(
        List<int> opciones,
        int tipo,
        GameObject prefab,
        int peso)
    {
        if (!PuedeAparecer(tipo, prefab))
            return;

        for (int i = 0; i < peso; i++)
        {
            opciones.Add(tipo);
        }
    }

    private void GenerarUnEnemigo()
    {
        List<int> opciones = new List<int>();

        // Más posibilidades para los enemigos frecuentes.
        AgregarOpcion(opciones, 0, enemigoTerrestre, 5);
        AgregarOpcion(opciones, 1, enemigoVolador, 1);
        AgregarOpcion(opciones, 2, enemigoPerseguidor, 4);
        AgregarOpcion(opciones, 3, calacaBlindada, 1);
        AgregarOpcion(opciones, 4, calabazaExplosiva, 4);

        if (opciones.Count == 0)
            return;

        int tipo = opciones[
            Random.Range(0, opciones.Count)
        ];

        GameObject prefab;
        float altura;

        switch (tipo)
        {
            case 0:
                prefab = enemigoTerrestre;
                altura = posicionYSuelo;
                break;

            case 1:
                prefab = enemigoVolador;
                altura = posicionYAire;
                break;

            case 2:
                prefab = enemigoPerseguidor;
                altura = jugador != null
                    ? jugador.position.y
                    : posicionYPerseguidor;
                break;

            case 3:
                prefab = calacaBlindada;
                altura = -1.48f;
                break;

            default:
                prefab = calabazaExplosiva;
                altura = -2.5f;
                break;
        }

        float xAparicion = posicionX;
        Quaternion rotacion = Quaternion.identity;

        if (tipo == 1 && voladorDesdeAmbosLados)
        {
            bool desdeIzquierda = Random.value < 0.5f;

            if (desdeIzquierda)
            {
                xAparicion = posicionXIzquierda;
                rotacion = Quaternion.Euler(0f, 180f, 0f);
            }
            else
            {
                xAparicion = posicionX;
                rotacion = Quaternion.identity;
            }
        }

        Vector3 posicion = new Vector3(
            xAparicion,
            altura,
            0f
        );

        GameObject enemigo = Instantiate(
            prefab,
            posicion,
            rotacion
        );

        enemigosActivos.Add(new EnemigoActivo
        {
            objeto = enemigo,
            tipo = tipo
        });
    }

    private void LimpiarEnemigosDestruidos()
    {
        enemigosActivos.RemoveAll(
            enemigo => enemigo.objeto == null
        );
    }
}
