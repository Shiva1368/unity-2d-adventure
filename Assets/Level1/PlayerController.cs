using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private bool isFacingRight = true;
    private GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
        if (rb == null) Debug.LogError("PlayerController requires a Rigidbody2D.", this);
    }

    void Update()
    {
        if (rb == null) return;
        float keyboardMove = Input.GetAxisRaw("Horizontal");
        float touchMove = AdventureTouchInput.Horizontal;
        float move = Mathf.Abs(touchMove) > 0.01f ? touchMove : keyboardMove;
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        if (move > 0.05f && !isFacingRight) Flip();
        else if (move < -0.05f && isFacingRight) Flip();

        bool jumpPressed = Input.GetButtonDown("Jump") || AdventureTouchInput.ConsumeJump();
        if (jumpPressed && Mathf.Abs(rb.velocity.y) < 0.08f)
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Apple"))
        {
            if (gameManager != null) gameManager.CollectApple();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Goal"))
        {
            if (gameManager != null) gameManager.SetGoalReached(true);
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }
}
