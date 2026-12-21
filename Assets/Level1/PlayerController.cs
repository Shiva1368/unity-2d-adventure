using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // Horizontal movement speed
    public float jumpForce = 10f; // Jump force

    private Rigidbody2D rb;
    private bool isFacingRight = true; // Whether the character is facing right
    private GameManager gameManager; // Reference to the GameManager

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>(); // Find the GameManager in the scene
    }

    void Update()
    {
        // Move left and right
        float move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        // Flip the character based on movement direction
        if (move > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (move < 0 && isFacingRight)
        {
            Flip();
        }

        // Jump
        if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.velocity.y) < 0.01f) // Only when vertical velocity is ~0 (treated as grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Collect apples
        if (collision.CompareTag("Apple"))
        {
            gameManager.CollectApple(); // Notify the GameManager that an apple was collected
            Destroy(collision.gameObject); // Remove the apple
        }

        // Reaching the goal
        if (collision.CompareTag("Goal")) // Check collision with the goal
        {
            gameManager.SetGoalReached(true); // Notify the GameManager that the goal was reached
        }
    }

    void Flip()
    {
        // Change the character's facing direction
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
