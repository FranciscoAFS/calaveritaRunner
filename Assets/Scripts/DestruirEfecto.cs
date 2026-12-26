using UnityEngine;

public class DestruirEfecto : MonoBehaviour
{
    [SerializeField] private float duracion = 0.6f;

    private void Start()
    {
        Destroy(gameObject, duracion);
    }
}