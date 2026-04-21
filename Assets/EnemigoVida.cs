using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemigoVida : MonoBehaviour
{
    public int vida = 5;
    public GameObject explosion;

    private bool muerto = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Misil") && !muerto)
        {
            vida--;
            Destroy(other.gameObject);

            if (vida <= 0)
            {
                muerto = true;
                StartCoroutine(Morir());
            }
        }
    }

    IEnumerator Morir()
    {
        if (explosion != null)
        {
            Instantiate(explosion, transform.position, Quaternion.identity);
        }

        // ocultar enemigo (NO destruir aún)
        GetComponent<SpriteRenderer>().enabled = false;

        yield return new WaitForSeconds(1.5f);

        // 🔥 reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}