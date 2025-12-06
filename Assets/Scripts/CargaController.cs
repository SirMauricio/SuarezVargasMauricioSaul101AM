using UnityEngine;
using System.Threading.Tasks; 
using UnityEngine.SceneManagement;
using System.Collections;

public class CargaController : MonoBehaviour
{
    public ShipController shipController;
    public float Inicializar = -10f;
    private bool isGameOver = false;

    void Update()
    {
        if (!isGameOver && shipController.Activo && transform.position.y < Inicializar)
        {
            isGameOver = true;

            shipController.Activo = false;

            HandleDefeat();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!isGameOver && shipController.Activo && other.CompareTag("Meta"))
        {
            isGameOver = true;

            shipController.Activo = false;

            Ganar();
        }
    }
    private void HandleDefeat()
    {

        shipController.Activo = false;

        StartCoroutine(Resetear(3f));
    }

    private IEnumerator Resetear(float delay)
    {

        yield return new WaitForSeconds(delay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private async void Ganar()
    {

        Debug.Log("la Nave del Olvido entregó su carga");

        int delayTimeMs = 4000;
        await Task.Delay(delayTimeMs);

        Time.timeScale = 0f;

    }
}