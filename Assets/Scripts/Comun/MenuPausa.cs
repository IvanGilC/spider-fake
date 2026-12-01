using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de pausa de las escenas de juego. Se abre y cierra con Escape.
// El prefab incluye el fondo, los cuatro botones y este mismo componente.
public class MenuPausa : MonoBehaviour
{
    public static MenuPausa Instancia { get; private set; }

    [Header("Referencias del prefab")]
    [SerializeField] private GameObject panelMenu;
    [SerializeField] private Button botonContinuar;
    [SerializeField] private Button botonReiniciar;
    [SerializeField] private Button botonControles;
    [SerializeField] private Button botonSalir;

    [Header("Controles")]
    [SerializeField] private string rutaPrefabControles = "Prefabs/Controles";

    private GameObject controles;
    private ControladorControles controladorControles;
    private bool menuAbierto;

    public bool MenuAbierto
    {
        get { return menuAbierto; }
    }

    private void Awake()
    {
        Instancia = this;
        AsegurarEventSystem();

        if (panelMenu != null)
        {
            panelMenu.SetActive(false);
        }

        RestaurarTiempo();
    }

    private void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
        }

        RestaurarTiempo();
    }

    private void Update()
    {
        bool controlesAbiertos =
            controladorControles != null && controladorControles.EstaAbierto;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Si los controles estan encima, Escape los cierra y vuelve a la pausa.
            if (controlesAbiertos)
            {
                CerrarControles();
            }
            else
            {
                Alternar();
            }

            return;
        }

        // El boton de cerrar del prefab de controles los oculta directamente.
        // En ese caso se vuelve a mostrar el panel de pausa.
        if (menuAbierto && !controlesAbiertos &&
            panelMenu != null && !panelMenu.activeSelf)
        {
            panelMenu.SetActive(true);
        }
    }

    public void Alternar()
    {
        if (menuAbierto)
        {
            Continuar();
        }
        else
        {
            Abrir();
        }
    }

    public void Abrir()
    {
        if (menuAbierto)
        {
            return;
        }

        menuAbierto = true;

        if (panelMenu != null)
        {
            panelMenu.SetActive(true);
        }

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void Continuar()
    {
        menuAbierto = false;

        if (panelMenu != null)
        {
            panelMenu.SetActive(false);
        }

        if (controles != null)
        {
            controles.SetActive(false);
        }

        RestaurarTiempo();
    }

    public void Reiniciar()
    {
        RestaurarTiempo();

        // Al recargar la escena vuelven los coleccionables de esta escena.
        // Las muertes se conservan porque viven en una variable estatica de
        // GameController y no se llama a ResetProgress.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MostrarControles()
    {
        // Si la instancia se perdio (por ejemplo al recargar el dominio de
        // scripts), se vuelve a crear en lugar de reutilizar referencias rotas.
        if (controles == null || controladorControles == null ||
            ControladorControles.Instancia != controladorControles)
        {
            if (controles != null)
            {
                Destroy(controles);
            }

            controles = null;
            controladorControles = null;
            CrearControles();
        }

        if (controles == null)
        {
            return;
        }

        if (panelMenu != null)
        {
            panelMenu.SetActive(false);
        }

        controles.SetActive(true);

        if (controladorControles != null)
        {
            // MenuPausa gestiona Escape mientras los controles estan abiertos.
            controladorControles.enabled = false;
            controladorControles.Mostrar();
        }
    }

    public void Salir()
    {
        RestaurarTiempo();
        Botones.CargarEscena(Botones.MenuSceneName);
    }

    private void CrearControles()
    {
        GameObject prefab = Resources.Load<GameObject>(rutaPrefabControles);
        if (prefab == null)
        {
            Debug.LogWarning("[MenuPausa] No se encontro " + rutaPrefabControles);
            return;
        }

        controles = Instantiate(prefab);
        controles.name = "Controles (pausa)";

        Canvas canvas = controles.GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = 101;
        }

        controladorControles = controles.GetComponent<ControladorControles>();
        if (controladorControles == null)
        {
            controladorControles = controles.AddComponent<ControladorControles>();
        }

        controladorControles.AsignarPanel(controles);
        controladorControles.enabled = false;
        controles.SetActive(false);
    }

    private void CerrarControles()
    {
        if (controladorControles != null)
        {
            controladorControles.Ocultar();
        }
        else if (controles != null)
        {
            controles.SetActive(false);
        }

        if (menuAbierto && panelMenu != null)
        {
            panelMenu.SetActive(true);
        }
    }

    private void RestaurarTiempo()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void AsegurarEventSystem()
    {
        if (EventSystem.current != null ||
            FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }
}
