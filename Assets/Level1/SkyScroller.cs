using UnityEngine;

public class SkyScroller : MonoBehaviour
{
    public float scrollSpeed = 0.5f; // Sky scroll speed
    private Vector2 startPosition;

    void Start()
    {
        // Store the sky's initial position
        startPosition = transform.position;
    }

    void Update()
    {
        // Horizontal sky movement
        float newPosition = Mathf.Repeat(Time.time * scrollSpeed, 10); // Repeating motion
        transform.position = startPosition + Vector2.left * newPosition;
    }
}
