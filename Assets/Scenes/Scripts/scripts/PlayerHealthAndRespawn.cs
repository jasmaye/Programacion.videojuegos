using UnityEngine;
using UnityEngine.SceneManagement;

// Handles player respawn points, fall limit, and collisions with hazards.
public class PlayerHealthAndRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Vector3 currentCheckpoint;

    [Header("Game Over Settings")]
    public int maxFalls = 3;
    public string gameOverSceneName = "Game_Over";
    private int currentFalls = 0;

    [Header("Animation")]
    public Animator characterAnimator;

    [Header("Audio Clips")]
    public AudioClip hazardSound;
    public AudioClip checkpointSound;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (characterAnimator == null)
        {
            characterAnimator = GetComponentInChildren<Animator>();
        }
    }

    private void Start()
    {
        // Use the starting position as the initial checkpoint
        currentCheckpoint = transform.position;
        currentFalls = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Handle hazard collision and check defeat condition
        if (collision.CompareTag("SwampWater"))
        {
            if (AudioManager.Instance != null && hazardSound != null)
            {
                AudioManager.Instance.PlaySFX(hazardSound);
            }

            currentFalls++;

            if (currentFalls >= maxFalls)
            {
                LoadGameOverScene();
                return;
            }

            RespawnAtLastCheckpoint();
        }

       
        if (collision.CompareTag("Checkpoint"))
        {
            currentCheckpoint = collision.transform.position;

            if (AudioManager.Instance != null && checkpointSound != null)
            {
                AudioManager.Instance.PlaySFX(checkpointSound);
            }
        }
    }

    public void RespawnAtLastCheckpoint()
    {
        // Place the player at the last checkpoint
        transform.position = currentCheckpoint;

       
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        // Trigger the respawn animation
        if (characterAnimator != null)
        {
            characterAnimator.SetTrigger("Respawn");
        }
    }

    private void LoadGameOverScene()
    {
        GameOverNavigation.SaveCurrentSceneForRetry();

        if (!string.IsNullOrEmpty(gameOverSceneName))
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
}