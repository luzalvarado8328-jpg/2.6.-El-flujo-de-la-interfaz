using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor.Animations;
using System.Collections.Generic;
using System.IO;

public class CrearLibroInteractivo : EditorWindow
{
    // ====================================================================
    // MENU PRINCIPAL
    // ====================================================================
    [MenuItem("Tools/Crear Libro Interactivo 2.6")]
    public static void CrearLibro()
    {
        if (!EditorUtility.DisplayDialog(
            "Crear Libro Interactivo 2.6",
            "Se crearan 5 escenas con toda la configuracion del libro interactivo.\n\n" +
            "Esto incluye:\n" +
            "- AnimatorControllers con estados Idle/Active\n" +
            "- AnimationClips para cada objeto\n" +
            "- UI de navegacion\n" +
            "- Objetos interactivos\n\n" +
            "¿Deseas continuar?",
            "Crear", "Cancelar"))
            return;

        CrearCarpetas();
        CrearTodasLasEscenas();
        ConfigurarBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Abrir la portada
        EditorSceneManager.OpenScene("Assets/Scenes/Portada.unity");

        EditorUtility.DisplayDialog("Listo",
            "Libro interactivo creado exitosamente.\n\n" +
            "5 escenas agregadas al Build Settings.\n" +
            "Presiona Play para probar.", "OK");
    }

    // ====================================================================
    // CARPETAS
    // ====================================================================
    static void CrearCarpetas()
    {
        string[] carpetas = new string[]
        {
            "Assets/Scenes",
            "Assets/Animations",
            "Assets/Animations/Controllers",
            "Assets/Animations/Clips",
            "Assets/Sprites",
            "Assets/Prefabs"
        };

        foreach (string carpeta in carpetas)
        {
            if (!AssetDatabase.IsValidFolder(carpeta))
            {
                string parent = Path.GetDirectoryName(carpeta).Replace("\\", "/");
                string folder = Path.GetFileName(carpeta);
                AssetDatabase.CreateFolder(parent, folder);
            }
        }
    }

    // ====================================================================
    // BUILD SETTINGS
    // ====================================================================
    static void ConfigurarBuildSettings()
    {
        string[] escenas = new string[]
        {
            "Assets/Scenes/Portada.unity",
            "Assets/Scenes/PaginaInteractiva.unity",
            "Assets/Scenes/PaginaAnimacion.unity",
            "Assets/Scenes/PaginaColisiones.unity",
            "Assets/Scenes/PaginaFinal.unity"
        };

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        foreach (string escena in escenas)
        {
            buildScenes.Add(new EditorBuildSettingsScene(escena, true));
        }
        EditorBuildSettings.scenes = buildScenes.ToArray();
    }

    // ====================================================================
    // CREAR TODAS LAS ESCENAS
    // ====================================================================
    static void CrearTodasLasEscenas()
    {
        CrearEscenaPortada();
        CrearEscenaPaginaInteractiva();
        CrearEscenaPaginaAnimacion();
        CrearEscenaPaginaColisiones();
        CrearEscenaPaginaFinal();
    }

    // ====================================================================
    // ESCENA 1: PORTADA
    // ====================================================================
    static void CrearEscenaPortada()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Fondo - camara ortografica para 2D
        Camera.main.orthographic = true;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.15f, 0.1f, 0.3f);

        // Canvas
        GameObject canvas = CrearCanvas();

        // Titulo
        GameObject titulo = CrearTextoUI(canvas, "Titulo", "Libro Interactivo",
            new Vector2(0, 100), 48, Color.white, TextAnchor.MiddleCenter);

        // Subtitulo
        CrearTextoUI(canvas, "Subtitulo", "Proyecto 2.6 - El flujo de la interfaz",
            new Vector2(0, 30), 24, new Color(0.8f, 0.8f, 1f), TextAnchor.MiddleCenter);

        // Instruccion
        CrearTextoUI(canvas, "Instruccion", "Haz clic en el titulo para ver la animacion",
            new Vector2(0, -30), 18, new Color(0.6f, 0.6f, 0.8f), TextAnchor.MiddleCenter);

        // Boton Siguiente
        CrearBotonNavegacion(canvas, "BtnSiguiente", "Siguiente >>",
            new Vector2(200, -200), "NextPage");

        // Animator para el titulo (escala pulso al hacer clic)
        AnimatorController tituloCtrl = CrearAnimatorControllerTrigger(
            "TituloAnimator", "onClick",
            CrearClipEscalaPulso("TituloPulso", 1f, 1.2f, 0.5f));

        // Agregar Animator y AnimationTrigger al titulo
        Animator tituloAnimator = titulo.AddComponent<Animator>();
        tituloAnimator.runtimeAnimatorController = tituloCtrl;

        AnimationTrigger tituloTrigger = titulo.AddComponent<AnimationTrigger>();
        tituloTrigger.mode = AnimationTrigger.Mode.Trigger;
        tituloTrigger.triggerParameter = "onClick";

        // EventSystem
        CrearEventSystem();

        // Navigator
        GameObject navObj = new GameObject("SceneNavigator");
        navObj.AddComponent<SceneNavigator>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Portada.unity");
    }

    // ====================================================================
    // ESCENA 2: PAGINA INTERACTIVA (Drag & Drop + Font Control)
    // ====================================================================
    static void CrearEscenaPaginaInteractiva()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera.main.orthographic = true;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.1f, 0.2f, 0.15f);

        // Canvas
        GameObject canvas = CrearCanvas();

        // Titulo de pagina
        CrearTextoUI(canvas, "TituloPagina", "Pagina Interactiva",
            new Vector2(0, 320), 36, Color.white, TextAnchor.MiddleCenter);

        // Texto editable para FontController
        GameObject textoEditable = CrearTextoUI(canvas, "TextoEditable",
            "Arrastra los objetos y cambia este texto con los botones de abajo.",
            new Vector2(0, 260), 24, Color.white, TextAnchor.MiddleCenter);
        RectTransform textoRT = textoEditable.GetComponent<RectTransform>();
        textoRT.sizeDelta = new Vector2(600, 80);

        // FontController
        GameObject fontCtrlObj = new GameObject("FontControllerObj");
        fontCtrlObj.transform.SetParent(canvas.transform, false);
        FontController fontCtrl = fontCtrlObj.AddComponent<FontController>();
        fontCtrl.targetText = textoEditable.GetComponent<Text>();

        // Botones de control de fuente
        CrearBotonFuente(canvas, "BtnAumentar", "A+", new Vector2(-250, -250),
            FontButtonWiring.FontAction.IncreaseFontSize);
        CrearBotonFuente(canvas, "BtnDisminuir", "A-", new Vector2(-150, -250),
            FontButtonWiring.FontAction.DecreaseFontSize);
        CrearBotonFuente(canvas, "BtnColor", "Color", new Vector2(-50, -250),
            FontButtonWiring.FontAction.CycleColor);
        CrearBotonFuente(canvas, "BtnBold", "Bold", new Vector2(50, -250),
            FontButtonWiring.FontAction.ToggleBold);
        CrearBotonFuente(canvas, "BtnItalic", "Italic", new Vector2(150, -250),
            FontButtonWiring.FontAction.ToggleItalic);

        // Objetos arrastrables - estrella y corazon, pequeños y separados
        CrearObjetoArrastrableConImagen("Estrella", "estrella", Color.yellow, new Vector3(-3, 0, 0));
        CrearObjetoArrastrableConImagen("Corazon", "corazon", Color.red, new Vector3(3, 0, 0));

        // Navegacion
        CrearBotonNavegacion(canvas, "BtnAnterior", "<< Anterior",
            new Vector2(-200, -330), "PreviousPage");
        CrearBotonNavegacion(canvas, "BtnSiguiente", "Siguiente >>",
            new Vector2(200, -330), "NextPage");

        CrearEventSystem();

        GameObject navObj = new GameObject("SceneNavigator");
        navObj.AddComponent<SceneNavigator>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PaginaInteractiva.unity");
    }

    // ====================================================================
    // ESCENA 3: PAGINA ANIMACION (Mecanim - objetos clicables)
    // ====================================================================
    static void CrearEscenaPaginaAnimacion()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera.main.orthographic = true;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.2f, 0.1f, 0.15f);
        Camera.main.orthographicSize = 6;

        // Canvas
        GameObject canvas = CrearCanvas();

        CrearTextoUI(canvas, "TituloPagina", "Pagina de Animaciones Mecanim",
            new Vector2(0, 330), 34, Color.white, TextAnchor.MiddleCenter);

        CrearTextoUI(canvas, "Instruccion",
            "Haz clic en cada objeto para activar su animacion",
            new Vector2(0, 290), 22, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleCenter);

        // Todos los objetos a 1.5 unidades de tamaño, bien separados

        // --- Sailor: rotacion al hacer clic (trigger) - IZQUIERDA ---
        AnimatorController sailorCtrl = CrearAnimatorControllerTrigger(
            "SailorAnimator", "onClick",
            CrearClipRotacion("SailorRotacion", 360f, 0.5f));

        Sprite sailorSprite = CargarSprite("sailor");
        GameObject sailor;
        if (sailorSprite != null)
            sailor = CrearSpriteConImagen("Sailor", sailorSprite, new Vector3(-5, 0.5f, 0), 1.5f);
        else
            sailor = CrearSprite("Sailor", Color.red, new Vector3(-5, 0.5f, 0), Vector3.one);
        Animator sailorAnim = sailor.AddComponent<Animator>();
        sailorAnim.runtimeAnimatorController = sailorCtrl;
        AnimationTrigger sailorTrigger = sailor.AddComponent<AnimationTrigger>();
        sailorTrigger.mode = AnimationTrigger.Mode.Trigger;
        sailorTrigger.triggerParameter = "onClick";

        CrearTextoMundo("SailorLabel", "Sailor\n(Clic = Rotacion)", new Vector3(-5, -1.2f, 0), 0.08f);

        // --- Estrella: escala pulso al hacer clic (trigger) - CENTRO ---
        AnimatorController estrellaCtrl = CrearAnimatorControllerTrigger(
            "EstrellaAnimator", "onClick",
            CrearClipEscalaPulso("EstrellaPulso", 1f, 1.5f, 0.4f));

        Sprite estrellaSprite = CargarSprite("estrella");
        GameObject estrella;
        if (estrellaSprite != null)
            estrella = CrearSpriteConImagen("Estrella", estrellaSprite, new Vector3(0, 0.5f, 0), 1.5f);
        else
            estrella = CrearSprite("Estrella", Color.yellow, new Vector3(0, 0.5f, 0), Vector3.one);
        Animator estrellaAnim = estrella.AddComponent<Animator>();
        estrellaAnim.runtimeAnimatorController = estrellaCtrl;
        AnimationTrigger estrellaTrigger = estrella.AddComponent<AnimationTrigger>();
        estrellaTrigger.mode = AnimationTrigger.Mode.Trigger;
        estrellaTrigger.triggerParameter = "onClick";

        CrearTextoMundo("EstrellaLabel", "Estrella\n(Clic = Escala)", new Vector3(0, -1.2f, 0), 0.08f);

        // --- Corazon: cambio de color al hacer clic (trigger) - DERECHA ---
        AnimatorController corazonCtrl = CrearAnimatorControllerTrigger(
            "CorazonAnimator", "onClick",
            CrearClipCambioColor("CorazonColor", Color.red, Color.magenta, 0.5f));

        Sprite corazonSprite = CargarSprite("corazon");
        GameObject corazon;
        if (corazonSprite != null)
            corazon = CrearSpriteConImagen("Corazon", corazonSprite, new Vector3(5, 0.5f, 0), 1.5f);
        else
            corazon = CrearSprite("Corazon", Color.red, new Vector3(5, 0.5f, 0), Vector3.one);
        Animator corazonAnim = corazon.AddComponent<Animator>();
        corazonAnim.runtimeAnimatorController = corazonCtrl;
        AnimationTrigger corazonTrigger = corazon.AddComponent<AnimationTrigger>();
        corazonTrigger.mode = AnimationTrigger.Mode.Trigger;
        corazonTrigger.triggerParameter = "onClick";

        CrearTextoMundo("CorazonLabel", "Corazon\n(Clic = Color)", new Vector3(5, -1.2f, 0), 0.08f);

        // Navegacion
        CrearBotonNavegacion(canvas, "BtnAnterior", "<< Anterior",
            new Vector2(-200, -340), "PreviousPage");
        CrearBotonNavegacion(canvas, "BtnSiguiente", "Siguiente >>",
            new Vector2(200, -340), "NextPage");

        CrearEventSystem();

        GameObject navObj = new GameObject("SceneNavigator");
        navObj.AddComponent<SceneNavigator>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PaginaAnimacion.unity");
    }

    // ====================================================================
    // ESCENA 4: PAGINA COLISIONES (Jugador WASD + Mecanim shake)
    // ====================================================================
    static void CrearEscenaPaginaColisiones()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera.main.orthographic = true;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.1f, 0.15f, 0.25f);

        // Canvas
        GameObject canvas = CrearCanvas();

        CrearTextoUI(canvas, "TituloPagina", "Pagina de Colisiones",
            new Vector2(0, 250), 32, Color.white, TextAnchor.MiddleCenter);

        CrearTextoUI(canvas, "Instruccion",
            "Mueve al jugador con WASD. Colisiona con los obstaculos.",
            new Vector2(0, 210), 18, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleCenter);

        // --- Jugador (usa sprite sailor) ---
        AnimatorController jugadorCtrl = CrearAnimatorControllerTrigger(
            "JugadorAnimator", "onCollision",
            CrearClipShake("JugadorShake", 0.1f, 0.3f));

        // Agregar bool isColliding tambien
        AgregarParametroBool(jugadorCtrl, "isColliding");

        Sprite sailorJugador = CargarSprite("sailor");
        GameObject jugador;
        if (sailorJugador != null)
            jugador = CrearSpriteConImagen("Jugador", sailorJugador, new Vector3(0, 0, 0), 1.2f);
        else
            jugador = CrearSprite("Jugador", Color.green, new Vector3(0, 0, 0), new Vector3(0.6f, 0.6f, 1f));

        // Rigidbody2D
        Rigidbody2D rb = jugador.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // BoxCollider2D
        jugador.AddComponent<BoxCollider2D>();

        // Scripts
        jugador.AddComponent<PlayerMovement>();
        jugador.AddComponent<CollisionDetection>();

        Animator jugadorAnim = jugador.AddComponent<Animator>();
        jugadorAnim.runtimeAnimatorController = jugadorCtrl;

        CollisionAnimator colAnim = jugador.AddComponent<CollisionAnimator>();
        colAnim.collisionTrigger = "onCollision";
        colAnim.collisionBool = "isColliding";

        // --- Paredes (bordes) ---
        CrearPared("ParedSuperior", new Vector3(0, 4, 0), new Vector2(18, 1), "Wall");
        CrearPared("ParedInferior", new Vector3(0, -4, 0), new Vector2(18, 1), "Wall");
        CrearPared("ParedIzquierda", new Vector3(-9, 0, 0), new Vector2(1, 9), "Wall");
        CrearPared("ParedDerecha", new Vector3(9, 0, 0), new Vector2(1, 9), "Wall");

        // --- Obstaculos clicables con Mecanim ---
        CrearObstaculoAnimado("Obstaculo1", Color.red, new Vector3(-3, 2, 0),
            "Obstaculo1Animator", CrearClipEscalaPulso("Obs1Pulso", 1f, 1.3f, 0.4f));
        CrearObstaculoAnimado("Obstaculo2", new Color(1f, 0.5f, 0f), new Vector3(3, 2, 0),
            "Obstaculo2Animator", CrearClipRotacion("Obs2Rotacion", 180f, 0.5f));
        CrearObstaculoAnimado("Obstaculo3", Color.magenta, new Vector3(0, -2, 0),
            "Obstaculo3Animator", CrearClipCambioColor("Obs3Color", Color.magenta, Color.cyan, 0.5f));

        // Navegacion
        CrearBotonNavegacion(canvas, "BtnAnterior", "<< Anterior",
            new Vector2(-200, -280), "PreviousPage");
        CrearBotonNavegacion(canvas, "BtnSiguiente", "Siguiente >>",
            new Vector2(200, -280), "NextPage");

        CrearEventSystem();

        // Tags
        CrearTagSiNoExiste("Wall");
        CrearTagSiNoExiste("Obstacle");
        CrearTagSiNoExiste("Ground");

        GameObject navObj = new GameObject("SceneNavigator");
        navObj.AddComponent<SceneNavigator>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PaginaColisiones.unity");
    }

    // ====================================================================
    // ESCENA 5: PAGINA FINAL
    // ====================================================================
    static void CrearEscenaPaginaFinal()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera.main.orthographic = true;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.15f, 0.1f, 0.3f);

        GameObject canvas = CrearCanvas();

        CrearTextoUI(canvas, "TituloPagina", "Resumen del Libro Interactivo",
            new Vector2(0, 280), 42, Color.white, TextAnchor.MiddleCenter);

        string resumen =
            "Funcionalidades integradas:\n\n" +
            "1. Navegacion entre escenas\n" +
            "2. Control de fuentes (tamanio, color, estilo)\n" +
            "3. Drag and Drop de objetos\n" +
            "4. Movimiento del jugador con WASD\n" +
            "5. Deteccion de colisiones con cambio de color\n" +
            "6. Estados de animacion Mecanim activados por clic\n" +
            "7. Animaciones Mecanim activadas por colision";

        GameObject textoResumen = CrearTextoUI(canvas, "TextoResumen", resumen,
            new Vector2(0, -10), 28, new Color(0.9f, 0.9f, 1f), TextAnchor.UpperCenter);
        textoResumen.GetComponent<RectTransform>().sizeDelta = new Vector2(800, 450);

        CrearTextoUI(canvas, "Credito", "Proyecto 2.6 - El flujo de la interfaz",
            new Vector2(0, -230), 24, new Color(0.6f, 0.6f, 0.8f), TextAnchor.MiddleCenter);

        // Boton para volver al inicio
        CrearBotonNavegacion(canvas, "BtnInicio", "<< Volver al Inicio",
            new Vector2(-200, -280), "PreviousPage", 0);

        // Boton Anterior
        CrearBotonNavegacion(canvas, "BtnAnterior", "<< Anterior",
            new Vector2(200, -280), "PreviousPage");

        CrearEventSystem();

        GameObject navObj = new GameObject("SceneNavigator");
        navObj.AddComponent<SceneNavigator>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PaginaFinal.unity");
    }

    // ====================================================================
    // HELPERS: UI
    // ====================================================================
    static Font ObtenerFont()
    {
        // Intentar varias opciones de font segun version de Unity
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font == null)
            font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        return font;
    }

    static GameObject CrearCanvas()
    {
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);

        return canvasObj;
    }

    static GameObject CrearTextoUI(GameObject parent, string name, string text,
        Vector2 pos, int fontSize, Color color, TextAnchor alignment)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent.transform, false);

        Text textComp = textObj.AddComponent<Text>();
        textComp.text = text;
        textComp.font = ObtenerFont();
        textComp.fontSize = fontSize;
        textComp.color = color;
        textComp.alignment = alignment;
        textComp.horizontalOverflow = HorizontalWrapMode.Overflow;
        textComp.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(800, 60);

        return textObj;
    }

    static void CrearBotonNavegacion(GameObject canvas, string name, string label,
        Vector2 pos, string methodName, int sceneIndex = -1)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(canvas.transform, false);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.3f, 0.5f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.3f, 0.4f, 0.6f);
        cb.pressedColor = new Color(0.15f, 0.2f, 0.4f);
        btn.colors = cb;

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(200, 50);

        // Texto del boton
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        Text textComp = textObj.AddComponent<Text>();
        textComp.text = label;
        textComp.font = ObtenerFont();
        textComp.fontSize = 20;
        textComp.color = Color.white;
        textComp.alignment = TextAnchor.MiddleCenter;

        RectTransform textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // Conectar navegacion via ButtonWiring (se conecta en runtime)
        ButtonWiring wiring = btnObj.AddComponent<ButtonWiring>();
        if (methodName == "NextPage")
            wiring.action = ButtonWiring.Action.NextPage;
        else if (methodName == "PreviousPage" && sceneIndex >= 0)
        {
            wiring.action = ButtonWiring.Action.GoToScene;
            wiring.sceneIndex = sceneIndex;
        }
        else
            wiring.action = ButtonWiring.Action.PreviousPage;
    }

    static void CrearBotonFuente(GameObject canvas, string name, string label,
        Vector2 pos, FontButtonWiring.FontAction fontAction)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(canvas.transform, false);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.3f, 0.3f, 0.3f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.4f, 0.4f, 0.4f);
        cb.pressedColor = new Color(0.2f, 0.2f, 0.2f);
        btn.colors = cb;

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(80, 40);

        // Texto
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        Text textComp = textObj.AddComponent<Text>();
        textComp.text = label;
        textComp.font = ObtenerFont();
        textComp.fontSize = 16;
        textComp.color = Color.white;
        textComp.alignment = TextAnchor.MiddleCenter;

        RectTransform textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // Conectar accion de fuente en runtime
        FontButtonWiring wiring = btnObj.AddComponent<FontButtonWiring>();
        wiring.action = fontAction;
    }

    static void CrearEventSystem()
    {
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }
    }

    // ====================================================================
    // HELPERS: SPRITES 2D
    // ====================================================================
    static GameObject CrearSprite(string name, Color color, Vector3 position, Vector3 scale)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = scale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = CrearSpriteBlanco();
        sr.color = color;

        // Collider2D para OnMouseDown
        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();

        return obj;
    }

    static Sprite CrearSpriteBlanco()
    {
        // Usar el sprite por defecto de Unity (Knob)
        Sprite knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        if (knob != null) return knob;

        // Fallback: crear textura blanca
        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
    }

    static void CrearObjetoArrastrable(string name, Color color, Vector3 position)
    {
        GameObject obj = CrearSprite(name, color, position, Vector3.one);
        obj.AddComponent<DragAndDrop>();
    }

    static void CrearObjetoArrastrableConImagen(string name, string spriteName, Color fallbackColor, Vector3 position)
    {
        Sprite sprite = CargarSprite(spriteName);
        GameObject obj;
        if (sprite != null)
            obj = CrearSpriteConImagen(name, sprite, position, 1.5f);
        else
            obj = CrearSprite(name, fallbackColor, position, new Vector3(0.8f, 0.8f, 1f));
        obj.AddComponent<DragAndDrop>();
    }

    /// <summary>
    /// Busca un sprite en Assets/Sprites/ por nombre (sin extension).
    /// Configura automaticamente el TextureImporter como Sprite si es necesario.
    /// </summary>
    static Sprite CargarSprite(string nombre)
    {
        string[] extensiones = { ".png", ".jpg", ".jpeg", ".psd", ".tga" };
        foreach (string ext in extensiones)
        {
            string path = "Assets/Sprites/" + nombre + ext;

            // Verificar si el archivo existe
            if (!System.IO.File.Exists(path)) continue;

            // Configurar import settings como Sprite
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null)
            {
                Debug.Log("Sprite cargado: " + path);
                return sprite;
            }
        }
        Debug.LogWarning("No se encontro sprite: " + nombre + " en Assets/Sprites/");
        return null;
    }

    /// <summary>
    /// Crea un GameObject con SpriteRenderer usando un sprite importado.
    /// Normaliza la escala para que el sprite mida targetSize unidades de ancho.
    /// </summary>
    static GameObject CrearSpriteConImagen(string name, Sprite sprite, Vector3 position, float targetSize = 1.5f)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

        // Calcular escala para que el sprite mida targetSize unidades
        float spriteWidth = sprite.bounds.size.x;
        float spriteHeight = sprite.bounds.size.y;
        float maxDimension = Mathf.Max(spriteWidth, spriteHeight);
        float scaleFactor = targetSize / maxDimension;
        obj.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();

        return obj;
    }

    static void CrearTextoMundo(string name, string text, Vector3 position, float charSize)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.position = position;

        TextMesh tm = textObj.AddComponent<TextMesh>();
        tm.text = text;
        tm.characterSize = charSize;
        tm.anchor = TextAnchor.UpperCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
        tm.fontSize = 50;
    }

    static void CrearPared(string name, Vector3 position, Vector2 size, string tag)
    {
        GameObject pared = new GameObject(name);
        pared.transform.position = position;
        pared.tag = tag;

        SpriteRenderer sr = pared.AddComponent<SpriteRenderer>();
        sr.sprite = CrearSpriteBlanco();
        sr.color = new Color(0.4f, 0.4f, 0.5f);
        pared.transform.localScale = new Vector3(size.x, size.y, 1);

        BoxCollider2D col = pared.AddComponent<BoxCollider2D>();
    }

    static void CrearObstaculoAnimado(string name, Color color, Vector3 position,
        string controllerName, AnimationClip clip)
    {
        AnimatorController ctrl = CrearAnimatorControllerTrigger(controllerName, "onClick", clip);

        GameObject obs = CrearSprite(name, color, position, Vector3.one);
        obs.tag = "Obstacle";

        Animator anim = obs.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        AnimationTrigger trigger = obs.AddComponent<AnimationTrigger>();
        trigger.mode = AnimationTrigger.Mode.Trigger;
        trigger.triggerParameter = "onClick";
    }

    // ====================================================================
    // ANIMATOR CONTROLLERS (Mecanim)
    // ====================================================================

    /// <summary>
    /// Crea un AnimatorController con estados Idle -> Active via trigger parameter.
    /// El estado Idle no tiene animacion. Active reproduce el clip y regresa a Idle.
    /// </summary>
    static AnimatorController CrearAnimatorControllerTrigger(string name, string triggerParam, AnimationClip activeClip)
    {
        string path = "Assets/Animations/Controllers/" + name + ".controller";

        // Si ya existe, eliminarlo
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null)
            AssetDatabase.DeleteAsset(path);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        // Parametro trigger
        controller.AddParameter(triggerParam, AnimatorControllerParameterType.Trigger);

        // Obtener la state machine del layer base
        AnimatorStateMachine rootSM = controller.layers[0].stateMachine;

        // Estado Idle (vacio - sin animacion)
        AnimatorState idleState = rootSM.AddState("Idle");
        rootSM.defaultState = idleState;

        // Crear clip vacio para Idle
        AnimationClip idleClip = new AnimationClip();
        idleClip.name = name + "_Idle";
        AssetDatabase.AddObjectToAsset(idleClip, controller);
        idleState.motion = idleClip;

        // Estado Active
        AnimatorState activeState = rootSM.AddState("Active");

        // Guardar clip de animacion en el controller
        activeClip.name = name + "_Active";
        AssetDatabase.AddObjectToAsset(activeClip, controller);
        activeState.motion = activeClip;

        // Transicion Idle -> Active (por trigger)
        AnimatorStateTransition toActive = idleState.AddTransition(activeState);
        toActive.AddCondition(AnimatorConditionMode.If, 0, triggerParam);
        toActive.hasExitTime = false;
        toActive.duration = 0.1f;

        // Transicion Active -> Idle (por exit time)
        AnimatorStateTransition toIdle = activeState.AddTransition(idleState);
        toIdle.hasExitTime = true;
        toIdle.exitTime = 1f;
        toIdle.duration = 0.1f;

        AssetDatabase.SaveAssets();
        return controller;
    }

    /// <summary>
    /// Crea un AnimatorController con estados Idle -> Active via bool parameter (toggle).
    /// </summary>
    static AnimatorController CrearAnimatorControllerToggle(string name, string boolParam, AnimationClip activeClip)
    {
        string path = "Assets/Animations/Controllers/" + name + ".controller";

        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null)
            AssetDatabase.DeleteAsset(path);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        controller.AddParameter(boolParam, AnimatorControllerParameterType.Bool);

        AnimatorStateMachine rootSM = controller.layers[0].stateMachine;

        // Idle
        AnimatorState idleState = rootSM.AddState("Idle");
        rootSM.defaultState = idleState;

        AnimationClip idleClip = new AnimationClip();
        idleClip.name = name + "_Idle";
        AssetDatabase.AddObjectToAsset(idleClip, controller);
        idleState.motion = idleClip;

        // Active (loop)
        AnimatorState activeState = rootSM.AddState("Active");

        activeClip.name = name + "_Active";

        // Configurar loop
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(activeClip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(activeClip, settings);

        AssetDatabase.AddObjectToAsset(activeClip, controller);
        activeState.motion = activeClip;

        // Idle -> Active (bool = true)
        AnimatorStateTransition toActive = idleState.AddTransition(activeState);
        toActive.AddCondition(AnimatorConditionMode.If, 0, boolParam);
        toActive.hasExitTime = false;
        toActive.duration = 0.1f;

        // Active -> Idle (bool = false)
        AnimatorStateTransition toIdle = activeState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, boolParam);
        toIdle.hasExitTime = false;
        toIdle.duration = 0.1f;

        AssetDatabase.SaveAssets();
        return controller;
    }

    static void AgregarParametroBool(AnimatorController controller, string paramName)
    {
        controller.AddParameter(paramName, AnimatorControllerParameterType.Bool);
    }

    // ====================================================================
    // ANIMATION CLIPS
    // ====================================================================

    /// <summary>
    /// Clip de escala pulso: crece y regresa al tamanio original.
    /// </summary>
    static AnimationClip CrearClipEscalaPulso(string name, float scaleBase, float scaleMax, float duration)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = name;

        // Scale X
        AnimationCurve curveX = new AnimationCurve();
        curveX.AddKey(0f, scaleBase);
        curveX.AddKey(duration * 0.3f, scaleMax);
        curveX.AddKey(duration, scaleBase);
        clip.SetCurve("", typeof(Transform), "localScale.x", curveX);

        // Scale Y
        AnimationCurve curveY = new AnimationCurve();
        curveY.AddKey(0f, scaleBase);
        curveY.AddKey(duration * 0.3f, scaleMax);
        curveY.AddKey(duration, scaleBase);
        clip.SetCurve("", typeof(Transform), "localScale.y", curveY);

        // Scale Z
        AnimationCurve curveZ = new AnimationCurve();
        curveZ.AddKey(0f, 1f);
        curveZ.AddKey(duration, 1f);
        clip.SetCurve("", typeof(Transform), "localScale.z", curveZ);

        return clip;
    }

    /// <summary>
    /// Clip de cambio de color (SpriteRenderer).
    /// </summary>
    static AnimationClip CrearClipCambioColor(string name, Color colorA, Color colorB, float duration)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = name;

        // Red
        AnimationCurve curveR = new AnimationCurve();
        curveR.AddKey(0f, colorA.r);
        curveR.AddKey(duration * 0.5f, colorB.r);
        curveR.AddKey(duration, colorA.r);
        clip.SetCurve("", typeof(SpriteRenderer), "m_Color.r", curveR);

        // Green
        AnimationCurve curveG = new AnimationCurve();
        curveG.AddKey(0f, colorA.g);
        curveG.AddKey(duration * 0.5f, colorB.g);
        curveG.AddKey(duration, colorA.g);
        clip.SetCurve("", typeof(SpriteRenderer), "m_Color.g", curveG);

        // Blue
        AnimationCurve curveB = new AnimationCurve();
        curveB.AddKey(0f, colorA.b);
        curveB.AddKey(duration * 0.5f, colorB.b);
        curveB.AddKey(duration, colorA.b);
        clip.SetCurve("", typeof(SpriteRenderer), "m_Color.b", curveB);

        // Alpha
        AnimationCurve curveA = new AnimationCurve();
        curveA.AddKey(0f, 1f);
        curveA.AddKey(duration, 1f);
        clip.SetCurve("", typeof(SpriteRenderer), "m_Color.a", curveA);

        return clip;
    }

    /// <summary>
    /// Clip de rotacion continua en Z.
    /// </summary>
    static AnimationClip CrearClipRotacion(string name, float degrees, float duration)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = name;

        // Rotacion en Z usando euler angles
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 0f);
        curve.AddKey(duration, degrees);

        // Hacer la curva lineal
        for (int i = 0; i < curve.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
        }

        clip.SetCurve("", typeof(Transform), "localEulerAngles.z", curve);

        return clip;
    }

    /// <summary>
    /// Clip de shake (temblor lateral rapido).
    /// </summary>
    static AnimationClip CrearClipShake(string name, float intensity, float duration)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = name;

        AnimationCurve curve = new AnimationCurve();
        int steps = 8;
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps * duration;
            float value = (i % 2 == 0) ? intensity : -intensity;
            if (i == 0 || i == steps) value = 0;
            curve.AddKey(t, value);
        }

        clip.SetCurve("", typeof(Transform), "localPosition.x", curve);

        return clip;
    }

    // ====================================================================
    // TAGS
    // ====================================================================
    static void CrearTagSiNoExiste(string tag)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        // Verificar si ya existe
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                return;
        }

        // Agregar
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }
}
