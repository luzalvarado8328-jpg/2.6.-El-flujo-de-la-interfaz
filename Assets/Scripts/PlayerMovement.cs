using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Movimiento horizontal
        float moveX = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            moveX = -1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            moveX = 1f;

        // Movimiento vertical (WASD completo)
        float moveY = 0f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            moveY = 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            moveY = -1f;

        rb.linearVelocity = new Vector2(moveX * speed, moveY * speed);

        // Voltear sprite segun direccion
        if (moveX > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
        else if (moveX < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
    }
}
