using UnityEngine;

public class EnemigoMovimiento : MonoBehaviour
{
    public float velocidad = 4f;

    private int direccion = 1; // 1 = derecha, -1 = izquierda
    private float limite;

    void Start()
    {
        // Calcula el borde de la pantalla automáticamente
        limite = Camera.main.orthographicSize * Camera.main.aspect;
    }

    void Update()
    {
        // Movimiento horizontal
        transform.position += new Vector3(direccion * velocidad * Time.deltaTime, 0, 0);

        // Cambia de dirección en los bordes
        if (transform.position.x >= limite)
        {
            direccion = -1;
        }
        else if (transform.position.x <= -limite)
        {
            direccion = 1;
        }
    }
}