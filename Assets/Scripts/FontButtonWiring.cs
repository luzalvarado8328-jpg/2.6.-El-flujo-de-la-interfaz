using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Conecta botones de control de fuente al FontController en runtime.
/// </summary>
public class FontButtonWiring : MonoBehaviour
{
    public enum FontAction { IncreaseFontSize, DecreaseFontSize, CycleColor, ToggleBold, ToggleItalic }

    public FontAction action;

    void Start()
    {
        FontController fc = Object.FindFirstObjectByType<FontController>();
        if (fc == null) return;

        Button btn = GetComponent<Button>();
        if (btn == null) return;

        switch (action)
        {
            case FontAction.IncreaseFontSize:
                btn.onClick.AddListener(fc.IncreaseFontSize);
                break;
            case FontAction.DecreaseFontSize:
                btn.onClick.AddListener(fc.DecreaseFontSize);
                break;
            case FontAction.CycleColor:
                btn.onClick.AddListener(fc.CycleColor);
                break;
            case FontAction.ToggleBold:
                btn.onClick.AddListener(fc.ToggleBold);
                break;
            case FontAction.ToggleItalic:
                btn.onClick.AddListener(fc.ToggleItalic);
                break;
        }
    }
}
