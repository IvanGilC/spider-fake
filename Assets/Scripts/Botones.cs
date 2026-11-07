using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Botones : MonoBehaviour
{
    
    public void Jugar()
    {
        SceneManager.LoadScene("Juego", LoadSceneMode.Single);
    }

    public void Controles()
    {
        SceneManager.LoadScene("Controles", LoadSceneMode.Single);
    }

    public void Salir()
    {
        Application.Quit();
    }

    public void Volver()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }

    public void EscenaFinal()
    {
        SceneManager.LoadScene("FinalBossScene", LoadSceneMode.Single);
    }

    public void Fin()
    {
        SceneManager.LoadScene("Fin", LoadSceneMode.Single);
    }
}
