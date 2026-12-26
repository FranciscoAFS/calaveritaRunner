
using System.Collections;
using UnityEngine;

public class EfectoDanioEnemigo : MonoBehaviour
{
    [SerializeField] private Color colorDanio = Color.red;
    [SerializeField] private float duracionColor = 0.15f;

    private SpriteRenderer[] sprites;
    private Color[] coloresOriginales;
    private Coroutine corrutina;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        coloresOriginales = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
            coloresOriginales[i] = sprites[i].color;

        Debug.Log(
            $"Efecto de daño preparado en {name}. Sprites: {sprites.Length}",
            this
        );
    }

    public void MostrarDanio()
    {
        Debug.Log($"¡{name} recibió el efecto visual de daño!", this);

        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogWarning($"No se encontraron SpriteRenderer en {name}.", this);
            return;
        }

        if (corrutina != null)
            StopCoroutine(corrutina);

        corrutina = StartCoroutine(DestelloRojo());
    }

    private IEnumerator DestelloRojo()
    {
        CambiarColor(colorDanio);
        yield return new WaitForSeconds(duracionColor);
        RestaurarColores();
        corrutina = null;
    }

    private void CambiarColor(Color color)
    {
        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite != null)
                sprite.color = color;
        }
    }

    private void RestaurarColores()
    {
        if (sprites == null || coloresOriginales == null)
            return;

        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null)
                sprites[i].color = coloresOriginales[i];
        }
    }

    private void OnDisable()
    {
        if (corrutina != null)
        {
            StopCoroutine(corrutina);
            corrutina = null;
        }

        RestaurarColores();
    }
}
