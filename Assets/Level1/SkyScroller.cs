using UnityEngine;

public class SkyScroller : MonoBehaviour
{
    public float scrollSpeed = 0.5f; // سرعت حرکت آسمان
    private Vector2 startPosition;

    void Start()
    {
        // موقعیت اولیه آسمان را ذخیره می‌کنیم
        startPosition = transform.position;
    }

    void Update()
    {
        // حرکت افقی آسمان
        float newPosition = Mathf.Repeat(Time.time * scrollSpeed, 10); // حرکت مکرر
        transform.position = startPosition + Vector2.left * newPosition;
    }
}
