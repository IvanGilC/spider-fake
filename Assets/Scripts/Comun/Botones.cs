using UnityEngine;
using UnityEngine.SceneManagement;

public class Botones : MonoBehaviour
{
    public const string MenuSceneName = "MenuScene";
    public const string ControlsSceneName = "ControlsScene";
    public const string TutorialSceneName = "TutorialScene";
    public const string CitySceneName = "CityScene";
    public const string FinalBossSceneName = "FinalBossScene";
    public const string FinalSceneName = "FinalScene";

    public void Jugar()
    {
        GameController.ResetProgress();
        CargarEscena(CitySceneName);
    }

    public void Controles()
    {
        // En el menu los controles son un panel superpuesto; en cualquier otra
        // escena se mantiene la escena independiente de controles.
        if (SceneManager.GetActiveScene().name == MenuSceneName &&
            ControladorControles.Instancia != null)
        {
            ControladorControles.Instancia.Mostrar();
            return;
        }

        CargarEscena(ControlsSceneName);
    }

    public void Tutorial()
    {
        CargarEscena(TutorialSceneName);
    }

    public void Volver()
    {
        // El boton del prefab de controles cierra el panel cuando esta abierto
        // en el menu. Fuera de ahi sigue siendo "volver al menu".
        if (ControladorControles.Instancia != null &&
            ControladorControles.Instancia.CerrarSiAbierto())
        {
            return;
        }

        CargarEscena(MenuSceneName);
    }

    public void ReiniciarJuego()
    {
        GameController.ResetProgress();
        CargarEscena(CitySceneName);
    }

    public void EscenaFinal()
    {
        CargarEscena(FinalBossSceneName);
    }

    public void Fin()
    {
        CargarEscena(FinalSceneName);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public static void CargarEscena(string nombreEscena)
    {
        if (!Application.CanStreamedLevelBeLoaded(nombreEscena))
        {
            Debug.LogError("[Botones] La escena '" + nombreEscena + "' no esta en Build Settings.");
            return;
        }

        SceneManager.LoadScene(nombreEscena, LoadSceneMode.Single);
    }
}
