using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Activa una animacion Mecanim al hacer clic en el objeto.
/// Funciona con UI (IPointerClickHandler) y sprites 2D (New Input System).
/// Criterio: la animacion SOLO se reproduce al interactuar, no antes.
/// </summary>
public class AnimationTrigger : MonoBehaviour, IPointerClickHandler
{
    public enum Mode { Trigger, Toggle }

    [Tooltip("Modo de activacion: Trigger (una vez) o Toggle (encender/apagar)")]
    public Mode mode = Mode.Trigger;

    [Tooltip("Nombre del parametro trigger en el Animator")]
    public string triggerParameter = "onClick";

    [Tooltip("Nombre del parametro bool en el Animator (solo para modo Toggle)")]
    public string boolParameter = "isActive";

    private Animator animator;
    private bool isToggled = false;
    private Camera mainCamera;

    void Start()
    {
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
    }

    // Para elementos UI con EventSystem
    public void OnPointerClick(PointerEventData eventData)
    {
        ActivateAnimation();
    }

    // Para sprites 2D con Collider2D (New Input System)
    void Update()
    {
        // Solo procesar si es un sprite 2D (no UI)
        if (GetComponent<SpriteRenderer>() == null) return;

        Mouse mouse = Mouse.current;
        if (mouse == null || mainCamera == null) return;
        if (!mouse.leftButton.wasPressedThisFrame) return;

        // Convertir posicion del mouse a mundo usando distancia correcta
        Vector2 screenPos = mouse.position.ReadValue();
        float zDist = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDist));

        Collider2D hit = Physics2D.OverlapPoint(new Vector2(worldPos.x, worldPos.y));

        if (hit != null && hit.gameObject == gameObject)
        {
            ActivateAnimation();
        }
    }

    private void ActivateAnimation()
    {
        if (animator == null) return;

        if (mode == Mode.Trigger)
        {
            animator.SetTrigger(triggerParameter);
        }
        else if (mode == Mode.Toggle)
        {
            isToggled = !isToggled;
            animator.SetBool(boolParameter, isToggled);
        }
    }
}
