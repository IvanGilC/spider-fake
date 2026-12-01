using UnityEngine;

// Panel de controles dentro de MenuScene. Se abre desde el boton "Controles"
// y se cierra con Escape o con el boton del propio prefab.
public class ControladorControles : MonoBehaviour
{
    public static ControladorControles Instancia { get; private set; }

    [SerializeField] private GameObject panelControles;

    private void Awake()
    {
        Instancia = this;
        if (panelControles != null)
        {
            panelControles.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
        }
    }

    public bool EstaAbierto
    {
        get { return panelControles != null && panelControles.activeSelf; }
    }

    // Permite reutilizar el prefab de controles desde MenuPausa, que lo crea
    // por codigo y necesita enlazar el panel sin usar el Inspector.
    public void AsignarPanel(GameObject panel)
    {
        // Tambien se asigna aqui por si el componente se crea por codigo y su
        // Awake no se ha ejecutado todavia.
        Instancia = this;
        panelControles = panel;

        if (panelControles != null)
        {
            panelControles.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && panelControles != null && panelControles.activeSelf)
        {
            Ocultar();
        }
    }

    public void Mostrar()
    {
        if (panelControles == null)
        {
            return;
        }

        panelControles.SetActive(true);
    }

    public void Ocultar()
    {
        if (panelControles == null)
        {
            return;
        }

        panelControles.SetActive(false);
    }

    // Devuelve true si habia un panel abierto y se ha cerrado. Botones.Volver
    // lo usa para que el boton del prefab cierre el panel en el menu sin
    // recargar la escena, y siga volviendo al menu en ControlsScene.
    public bool CerrarSiAbierto()
    {
        if (panelControles == null || !panelControles.activeSelf)
        {
            return false;
        }

        Ocultar();
        return true;
    }
}
