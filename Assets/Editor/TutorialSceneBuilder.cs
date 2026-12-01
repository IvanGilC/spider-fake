using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Unity.Cinemachine;

// Genera TutorialScene con los prefabs del proyecto.
// Se ejecuta desde Herramientas > Construir TutorialScene (o en batch con -executeMethod).
public static class TutorialSceneBuilder
{
    private const string EscenaTutorial = "Assets/Scenes/TutorialScene.unity";
    private const string EscenaMenu = "Assets/Scenes/MenuScene.unity";

    private const string SueloPath = "Assets/Resources/Prefabs/CityScene/Props/SueloCity.prefab";
    private const string PlayerPath = "Assets/Resources/Prefabs/Jugador/player 1.prefab";
    private const string VcamPath = "Assets/Resources/Prefabs/CityScene/Camaras/CM vcam1.prefab";
    private const string CheckpointPath = "Assets/Resources/Prefabs/CityScene/Checkpoints/Checkpoint.prefab";
    private const string GanchoPath = "Assets/Resources/Prefabs/FinalBossScene/Escenario/gancho_final.prefab";
    private const string EdificioEscalablePath = "Assets/Resources/Prefabs/CityScene/Edificios/EdificioLadrillo.prefab";
    private const string EdificioNoEscalablePath = "Assets/Resources/Prefabs/CityScene/Edificios/EdificioMojado.prefab";
    private const string FuentePath = "Assets/Resources/Fonts/HOMOARAK SDF.asset";

    private const float SueloY = -5f;
    private const float SueloArriba = SueloY + 0.5f;

    [MenuItem("Herramientas/Construir TutorialScene")]
    public static void ConstruirTodo()
    {
        ConstruirEscena();
        AgregarAlBuildSettings();
        AgregarBotonTutorialAlMenu();

        EditorSceneManager.OpenScene(EscenaTutorial, OpenSceneMode.Single);
        Debug.Log("[TutorialSceneBuilder] TutorialScene creada y anadida al Build Settings.");
    }

    private static void ConstruirEscena()
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Sprite cuadrado = AssetDatabase.LoadAssetAtPath<GameObject>(SueloPath)
            .GetComponent<SpriteRenderer>().sprite;
        TMP_FontAsset fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FuentePath);
        if (fuente == null)
            fuente = TMP_Settings.defaultFontAsset;

        CrearCielo();
        CrearSuelo("Suelo - zona 1", 20f, 60f);   // -10 .. 50
        CrearSuelo("Suelo - zona 2", 91f, 58f);   // 62 .. 120

        CrearFondoUrbano();

        GameObject jugador = Instanciar(PlayerPath, "player 1", new Vector3(0f, -3.5f, 0f));
        CrearCamara(jugador);

        // 1) Movimiento
        CrearTexto(
            "MOVIMIENTO\nA / D o ← → para caminar\nESPACIO para saltar",
            new Vector3(7f, 1.8f, 0f), 14f, fuente);

        // 2) Trepar
        GameObject escalable = Instanciar(
            EdificioEscalablePath, "Pared escalable", new Vector3(30f, 0f, 0f));
        ColocarSobreSuelo(escalable, SueloArriba);
        CrearTexto(
            "TREPAR\nAcercate al ladrillo y manten X\n↑ / ↓ para subir y bajar",
            new Vector3(23f, 2.2f, 0f), 13f, fuente);

        // 3) Telarana (hueco con dos ganchos)
        CrearPeligro("Peligro - hueco", new Vector3(56f, -7.2f, 0f), new Vector3(13f, 1.2f, 1f), cuadrado);
        Instanciar(GanchoPath, "Gancho 1", new Vector3(54f, 6f, 0f));
        Instanciar(GanchoPath, "Gancho 2", new Vector3(58.5f, 6f, 0f));
        CrearTexto(
            "TELARANA\nAcercate al gancho y manten C para balancearte\nESPACIO para saltar - suelta C para soltarte",
            new Vector3(51f, 2.6f, 0f), 16f, fuente);

        // 4) No se puede trepar
        GameObject noEscalable = Instanciar(
            EdificioNoEscalablePath, "Pared NO escalable", new Vector3(78f, 0f, 0f));
        ColocarSobreSuelo(noEscalable, SueloArriba);
        SetLayerRecursivo(noEscalable, 0);
        CrearTexto(
            "NO TODO SE PUEDE TREPAR\nEl edificio mojado no es escalable\nUsa la telarana o busca ladrillos",
            new Vector3(71f, 2.6f, 0f), 15f, fuente);

        // 5) Lo que te mata
        CrearPeligro("Peligro - mortifero", new Vector3(98f, -3.9f, 0f), new Vector3(2.4f, 1f, 1f), cuadrado);
        CrearTexto(
            "PELIGRO\nEsto te mata\nVolveras al ultimo checkpoint",
            new Vector3(95f, 2.2f, 0f), 13f, fuente);

        CrearTexto("FIN DEL TUTORIAL", new Vector3(113f, 1f, 0f), 10f, fuente);

        // Un checkpoint despues de cada ensenanza.
        float[] checkpoints = { 18f, 42f, 64f, 88f, 108f };
        for (int i = 0; i < checkpoints.Length; i++)
        {
            Instanciar(CheckpointPath, "Checkpoint " + (i + 1), new Vector3(checkpoints[i], -4f, 0f));
        }

        EditorSceneManager.SaveScene(escena, EscenaTutorial);
    }

    private static void CrearCielo()
    {
        GameObject cielo = Instanciar(SueloPath, "Cielo de dia", new Vector3(55f, 8f, 0f));
        cielo.transform.localScale = new Vector3(160f, 50f, 1f);
        SpriteRenderer sr = cielo.GetComponent<SpriteRenderer>();
        sr.color = new Color(0.56f, 0.78f, 0.95f, 1f);
        sr.sortingOrder = -100;
        foreach (Collider2D c in cielo.GetComponentsInChildren<Collider2D>(true))
            c.enabled = false;
    }

    private static void CrearSuelo(string nombre, float centroX, float largo)
    {
        GameObject suelo = Instanciar(SueloPath, nombre, new Vector3(centroX, SueloY, 0f));
        suelo.transform.localScale = new Vector3(largo, 1f, 1f);
        SpriteRenderer sr = suelo.GetComponent<SpriteRenderer>();
        sr.color = new Color(0.42f, 0.38f, 0.32f, 1f);
        sr.sortingOrder = 5;
    }

    private static void CrearFondoUrbano()
    {
        string[] prefabs =
        {
            EdificioEscalablePath,
            "Assets/Resources/Prefabs/CityScene/Edificios/EdificioVidrio.prefab",
            EdificioNoEscalablePath,
            "Assets/Resources/Prefabs/CityScene/Edificios/EdificioLadrillo3.prefab"
        };

        for (int i = 0; i < 12; i++)
        {
            float x = -8f + i * 11f;
            GameObject edificio = Instanciar(prefabs[i % prefabs.Length], "Ciudad fondo " + i, new Vector3(x, 0f, 0f));

            float escalaY = 0.75f + (i % 3) * 0.18f;
            edificio.transform.localScale = new Vector3(1f, escalaY, 1f);

            SpriteRenderer sr = edificio.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                float alto = sr.bounds.size.y;
                edificio.transform.position = new Vector3(x, SueloArriba + alto * 0.5f, 0f);
            }

            SetLayerRecursivo(edificio, 0);
            foreach (Collider2D c in edificio.GetComponentsInChildren<Collider2D>(true))
                c.enabled = false;
            foreach (Light2D luz in edificio.GetComponentsInChildren<Light2D>(true))
                luz.enabled = false;
            foreach (SpriteRenderer r in edificio.GetComponentsInChildren<SpriteRenderer>(true))
            {
                r.sortingOrder = -10;
                r.color = new Color(0.78f, 0.83f, 0.9f, 1f);
            }
        }
    }

    private static void CrearCamara(GameObject jugador)
    {
        GameObject camara = new GameObject("Main Camera");
        camara.tag = "MainCamera";
        camara.transform.position = new Vector3(0f, 0f, -10f);

        Camera cam = camara.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.56f, 0.78f, 0.95f, 1f);
        camara.AddComponent<AudioListener>();
        camara.AddComponent<CinemachineBrain>();
        if (camara.GetComponent<UniversalAdditionalCameraData>() == null)
            camara.AddComponent<UniversalAdditionalCameraData>();

        GameObject vcamGo = Instanciar(VcamPath, "CM vcam Tutorial", new Vector3(0f, 0f, -10f));
        CinemachineVirtualCamera vcam = vcamGo.GetComponent<CinemachineVirtualCamera>();
        if (vcam != null)
        {
            vcam.Follow = jugador.transform;
            vcam.LookAt = jugador.transform;
            vcam.m_Lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            vcam.m_Lens.OrthographicSize = 6f;
        }
    }

    private static void CrearPeligro(string nombre, Vector3 pos, Vector3 escala, Sprite sprite)
    {
        GameObject peligro = new GameObject(nombre);
        peligro.transform.position = pos;
        peligro.transform.localScale = escala;
        peligro.layer = LayerMask.NameToLayer("Muerte");
        peligro.tag = "Muerte";

        SpriteRenderer sr = peligro.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(0.85f, 0.12f, 0.12f, 1f);
        sr.sortingOrder = 8;

        BoxCollider2D col = peligro.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = Vector2.one;
    }

    private static void CrearTexto(string contenido, Vector3 pos, float ancho, TMP_FontAsset fuente)
    {
        GameObject go = new GameObject("Texto - " + contenido.Split('\n')[0]);
        go.transform.position = pos;

        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = contenido;
        if (fuente != null)
            tmp.font = fuente;
        tmp.fontSize = 2f;
        tmp.color = new Color(0.06f, 0.1f, 0.22f, 1f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.rectTransform.sizeDelta = new Vector2(ancho, 6f);

        Renderer renderer = tmp.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sortingOrder = 50;
    }

    private static GameObject Instanciar(string ruta, string nombre, Vector3 pos)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
        if (prefab == null)
            throw new Exception("[TutorialSceneBuilder] No se encontro el prefab: " + ruta);

        GameObject go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        go.name = nombre;
        go.transform.position = pos;
        return go;
    }

    private static void ColocarSobreSuelo(GameObject go, float sueloArriba)
    {
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null)
            return;

        float alto = sr.bounds.size.y;
        go.transform.position = new Vector3(
            go.transform.position.x,
            sueloArriba + alto * 0.5f,
            go.transform.position.z);
    }

    private static void SetLayerRecursivo(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
    }

    private static void AgregarAlBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == EscenaTutorial))
            scenes.Add(new EditorBuildSettingsScene(EscenaTutorial, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void AgregarBotonTutorialAlMenu()
    {
        var menu = EditorSceneManager.OpenScene(EscenaMenu, OpenSceneMode.Single);

        GameObject plantillaGo = GameObject.Find("COntroles");
        if (plantillaGo == null)
        {
            Debug.LogWarning("[TutorialSceneBuilder] No se encontro el boton COntroles en MenuScene.");
            return;
        }

        Button plantilla = plantillaGo.GetComponent<Button>();
        if (plantilla == null)
        {
            Debug.LogWarning("[TutorialSceneBuilder] El objeto COntroles no tiene Button.");
            return;
        }

        GameObject copia = UnityEngine.Object.Instantiate(plantilla.gameObject, plantilla.transform.parent);
        copia.name = "Boton Tutorial";

        RectTransform plantillaRt = plantilla.GetComponent<RectTransform>();
        RectTransform copiaRt = copia.GetComponent<RectTransform>();
        copiaRt.anchoredPosition = plantillaRt.anchoredPosition + new Vector2(0f, -130f);

        TextMeshProUGUI texto = copia.GetComponentInChildren<TextMeshProUGUI>();
        if (texto != null)
            texto.text = "TUTORIAL";

        Button boton = copia.GetComponent<Button>();
        Botones acciones = copia.GetComponent<Botones>();
        if (boton != null && acciones != null)
        {
            boton.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(boton.onClick, new UnityAction(acciones.Tutorial));
        }

        EditorSceneManager.SaveScene(menu);
    }
}
