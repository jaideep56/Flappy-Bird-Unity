using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FindFirstObjectByType<ScoreManager>().AddScore();
            Destroy(gameObject); // prevents double scoring
        }
    }
}