using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextZone : MonoBehaviour
{
    [Tooltip("Escribe el nombre exacto de la escena a la que pasa al tocar este trigger")]
    public string nextSceneName;

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return;

        if (other.CompareTag("Player"))
        {
            isLoading = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
