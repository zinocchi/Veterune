using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameOverUI gameOverManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player died!");

        if(gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
        else
        {
            // fallback: restart scene immediately
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
