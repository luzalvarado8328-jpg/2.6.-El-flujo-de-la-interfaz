using UnityEngine;

public class CollisionDetection : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            spriteRenderer.color = Color.red;
            Debug.Log("Colision detectada con: " + collision.gameObject.name);
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            spriteRenderer.color = Color.yellow;
            Debug.Log("Colision con obstaculo: " + collision.gameObject.name);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        spriteRenderer.color = originalColor;
    }
}
