using UnityEngine;

public class LanternLaser : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    [Min(0.01f)] public float lifetime = 0.5f;
    private Color color;

    private void OnEnable()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) color = spriteRenderer.color;
        else color.a = lifetime;
    }

    private void Update()
    {
        color.a = Mathf.Max(0f, color.a - Time.deltaTime);
        if (spriteRenderer != null) spriteRenderer.color = color;
        if (color.a == 0f) Destroy(gameObject);
    }
}
