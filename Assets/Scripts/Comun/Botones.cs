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
        CargarEscena(ControlsSceneName);
    }

    public void Tutorial()
    {
        CargarEscena(TutorialSceneName);
    }

    public void Volver()
    {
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
            Debug.LogError("[Botones] La escena '" + nombreEscena + "' no está en Build Settings.");
            return;
        }

        SceneManager.LoadScene(nombreEscena, LoadSceneMode.Single);
    }
}
