using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Permite arrastrar objetos 2D con el mouse usando el New Input System.
/// </summary>
public class DragAndDrop : MonoBehaviour
{
    private Vector3 offset;
    private Camera mainCamera;
    private bool isDragging = false;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || mainCamera == null) return;

        Vector3 mouseWorldPos = MouseToWorld(mouse);

        if (mouse.leftButton.wasPressedThisFrame)
        {
            Collider2D hit = Physics2D.OverlapPoint(mouseWorldPos);
            if (hit != null && hit.gameObject == gameObject)
            {
                isDragging = true;
                offset = transform.position - mouseWorldPos;
            }
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector3 newPos = MouseToWorld(mouse) + offset;
            transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
        }
    }

    private Vector3 MouseToWorld(Mouse mouse)
    {
        Vector2 screenPos = mouse.position.ReadValue();
        // Usar la distancia de la camara al plano z=0 para conversion correcta
        float zDist = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDist));
        worldPos.z = 0f;
        return worldPos;
    }
}
