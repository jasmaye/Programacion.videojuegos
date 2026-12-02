using UnityEngine;
using UnityEngine.SceneManagement;

//Script corrected by AI
// Handles restarting the last played level and returning to the main menu from Game Over.
public class GameOverNavigation : MonoBehaviour
{
    public const string LastPlayedSceneKey = "LastPlayedScene";

    [Header("Scene Names")]
    public string defaultRetryScene = "Zone01_AnxietyFog";
    public string mainMenuScene = "SC_MainMenu";

    [Header("Optional Audio")]
    public AudioSource uiAudioSource;
    public AudioClip clickClip;

    public static void SaveCurrentSceneForRetry()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (!string.IsNullOrEmpty(currentScene))
        {
            PlayerPrefs.SetString(LastPlayedSceneKey, currentScene);
            PlayerPrefs.Save();
        }
    }

    public void RetryLevel()
    {
        PlayClickSound();
        Time.timeScale = 1f;

        string targetScene = PlayerPrefs.GetString(LastPlayedSceneKey, defaultRetryScene);
        if (string.IsNullOrEmpty(targetScene))
        {
            targetScene = defaultRetryScene;
        }

        SceneManager.LoadScene(targetScene);
    }

    public void ReturnToMainMenu()
    {
        PlayClickSound();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    private void PlayClickSound()
    {
        if (uiAudioSource != null && clickClip != null)
        {
            uiAudioSource.PlayOneShot(clickClip);
        }
    }
}