using UnityEngine;

public class Goal : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // اطلاع به GameManager که هدف محقق شده
            gameManager.SetGoalReached(true);
        }
    }
}
