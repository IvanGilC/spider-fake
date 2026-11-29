using UnityEngine;

// Panel de controles dentro de MenuScene. Se abre desde el botón "Controles"
// y se cierra con Escape o con el botón del propio prefab.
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

    // Devuelve true si había un panel abierto y se ha cerrado. Botones.Volver
    // lo usa para que el botón del prefab cierre el panel en el menú sin
    // recargar la escena, y siga volviendo al menú en ControlsScene.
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
