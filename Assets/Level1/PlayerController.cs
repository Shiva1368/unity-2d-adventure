using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // سرعت حرکت به چپ و راست
    public float jumpForce = 10f; // نیروی پرش

    private Rigidbody2D rb;
    private bool isFacingRight = true; // جهت چهره کاراکتر
    private GameManager gameManager; // گیم منیجر برای ارتباط با آن

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>(); // پیدا کردن GameManager در صحنه
    }

    void Update()
    {
        // حرکت به چپ و راست
        float move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        // چرخش کاراکتر بر اساس جهت حرکت
        if (move > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (move < 0 && isFacingRight)
        {
            Flip();
        }

        // پرش
        if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.velocity.y) < 0.01f) // فقط وقتی روی زمین است
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // جمع کردن سیب‌ها
        if (collision.CompareTag("Apple"))
        {
            gameManager.CollectApple(); // به گیم منیجر اعلام می‌کنیم سیب جمع شده
            Destroy(collision.gameObject); // حذف سیب
        }

        // رسیدن به هدف (Goal)
        if (collision.CompareTag("Goal")) // چک کردن برخورد با هدف
        {
            gameManager.SetGoalReached(true); // به گیم منیجر اعلام می‌کنیم هدف محقق شده
        }
    }

    void Flip()
    {
        // تغییر جهت چهره کاراکتر
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
