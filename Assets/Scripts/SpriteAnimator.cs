using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    [Tooltip("Array de sprites que conforman la animacion")]
    public Sprite[] frames;

    [Tooltip("Velocidad de la animacion en frames por segundo")]
    public float framesPerSecond = 10f;

    [Tooltip("Si no hay frames asignados, animar colores automaticamente")]
    public bool autoColorAnimation = true;

    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float timer;

    // Colores para animacion automatica (simula fuego)
    private Color[] fireColors = new Color[]
    {
        new Color(1f, 0.2f, 0f),
        new Color(1f, 0.4f, 0f),
        new Color(1f, 0.6f, 0.1f),
        new Color(1f, 0.3f, 0f),
        new Color(0.9f, 0.1f, 0f),
        new Color(1f, 0.5f, 0.05f)
    };

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float interval = 1f / framesPerSecond;

        if (timer >= interval)
        {
            timer -= interval;

            if (frames != null && frames.Length > 0)
            {
                currentFrame = (currentFrame + 1) % frames.Length;
                spriteRenderer.sprite = frames[currentFrame];
            }
            else if (autoColorAnimation && spriteRenderer != null)
            {
                currentFrame = (currentFrame + 1) % fireColors.Length;
                spriteRenderer.color = fireColors[currentFrame];

                // Efecto de escala sutil para simular movimiento de fuego
                float scaleVariation = 1f + Mathf.Sin(Time.time * 5f) * 0.1f;
                transform.localScale = new Vector3(
                    Mathf.Abs(transform.localScale.x) * scaleVariation,
                    Mathf.Abs(transform.localScale.y) * (1f + Mathf.Sin(Time.time * 7f) * 0.15f),
                    1f);
            }
        }
    }
}
