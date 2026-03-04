using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Se agrega automaticamente a los botones de navegacion.
/// Conecta los botones al SceneNavigator en Start().
/// </summary>
public class ButtonWiring : MonoBehaviour
{
    public enum Action { NextPage, PreviousPage, GoToScene }

    public Action action = Action.NextPage;
    public int sceneIndex = 0;

    void Start()
    {
        SceneNavigator nav = Object.FindFirstObjectByType<SceneNavigator>();
        if (nav == null) return;

        Button btn = GetComponent<Button>();
        if (btn == null) return;

        switch (action)
        {
            case Action.NextPage:
                btn.onClick.AddListener(nav.NextPage);
                break;
            case Action.PreviousPage:
                btn.onClick.AddListener(nav.PreviousPage);
                break;
            case Action.GoToScene:
                btn.onClick.AddListener(() => nav.GoToScene(sceneIndex));
                break;
        }
    }
}
