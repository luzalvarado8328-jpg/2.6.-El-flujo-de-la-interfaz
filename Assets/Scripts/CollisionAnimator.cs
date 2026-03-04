using UnityEngine;

/// <summary>
/// Activa animaciones Mecanim al detectar colisiones.
/// Trabaja junto a CollisionDetection.cs (cambio de color + animacion).
/// </summary>
public class CollisionAnimator : MonoBehaviour
{
    [Tooltip("Nombre del trigger para activar animacion de colision")]
    public string collisionTrigger = "onCollision";

    [Tooltip("Nombre del bool que indica si esta colisionando")]
    public string collisionBool = "isColliding";

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Obstacle"))
        {
            if (animator != null)
            {
                animator.SetTrigger(collisionTrigger);
                animator.SetBool(collisionBool, true);
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Obstacle"))
        {
            if (animator != null)
            {
                animator.SetBool(collisionBool, false);
            }
        }
    }
}
