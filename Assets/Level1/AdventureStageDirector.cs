using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class AdventureStageDirector : MonoBehaviour
{
    private static readonly Color[] Sky =
    {
        new Color(0.52f, 0.76f, 0.91f),
        new Color(0.16f, 0.13f, 0.25f),
        new Color(0.72f, 0.79f, 0.91f),
        new Color(0.84f, 0.53f, 0.28f),
        new Color(0.13f, 0.22f, 0.32f)
    };
    private static readonly string[] Names =
    {
        "Emerald Forest", "Mystic Cavern", "Cloudpeak Mountain", "Ancient Temple", "The Final Realm"
    };

    private void Start()
    {
        int stage = Mathf.Clamp(PlayerPrefs.GetInt("AdventureStage", 1), 1, 5);
        var camera = Camera.main;
        if (camera != null) camera.backgroundColor = Sky[stage - 1];
        if (stage > 1) BuildStageChallenge(stage);
        Debug.Log("Adventure — Stage " + stage + ": " + Names[stage - 1]);
    }

    private void BuildStageChallenge(int stage)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        float startX = player.transform.position.x + 5.5f;
        float groundY = player.transform.position.y - 1.25f;
        int count = stage + 1;

        for (int i = 0; i < count; i++)
        {
            float x = startX + i * 4.2f;
            float y = groundY + ((i % 2 == 0) ? 1.0f : 2.0f);
            CreatePlatform("Stage " + stage + " Platform " + (i + 1), new Vector2(x, y), new Vector2(2.4f, 0.28f), PlatformColor(stage), i % 2 == 0);
        }
    }

    private static Color PlatformColor(int stage)
    {
        switch (stage)
        {
            case 2: return new Color(0.42f, 0.35f, 0.62f);
            case 3: return new Color(0.72f, 0.82f, 0.91f);
            case 4: return new Color(0.76f, 0.48f, 0.25f);
            default: return new Color(0.28f, 0.67f, 0.69f);
        }
    }

    private static void CreatePlatform(string name, Vector2 position, Vector2 size, Color color, bool moving)
    {
        var go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = RuntimeSquareSprite.Get();
        renderer.color = color;
        renderer.sortingOrder = 4;
        var collider = go.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
        if (moving) go.AddComponent<AdventureMovingPlatform>();
    }
}

public sealed class AdventureMovingPlatform : MonoBehaviour
{
    private Vector3 origin;
    private void Start() { origin = transform.position; }
    private void Update()
    {
        transform.position = origin + Vector3.up * (Mathf.Sin(Time.time * 1.35f) * 0.65f);
    }
}

public static class RuntimeSquareSprite
{
    private static Sprite sprite;
    public static Sprite Get()
    {
        if (sprite != null) return sprite;
        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return sprite;
    }
}
