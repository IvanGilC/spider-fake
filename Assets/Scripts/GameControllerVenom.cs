using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControllerVenom : MonoBehaviour
{
   

    GameObject coche;
    Transform spawnCoche;
    GameObject luzGlobal;
    CameraController cameraController;
    float minIntensity;
    bool bajar;

    // Start is called before the first frame update
    void Start()
    {
        luzGlobal = GameObject.Find("LuzGlobal");
        minIntensity = 0f;
        cameraController = FindObjectOfType(typeof(CameraController)) as CameraController;
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void establecerLuz(bool luzBool)
    {
        bajar = luzBool;
        UnityEngine.Rendering.Universal.Light2D luz = luzGlobal.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (bajar)
        {
            bajarLuz();
            cameraController.menosVision();
        }
        else
        {
            resetLuz();
            cameraController.restartVision();
        }
    }

    private void bajarLuz()
    {
        UnityEngine.Rendering.Universal.Light2D luz = luzGlobal.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (luz.intensity > minIntensity && bajar)
        {
            luz.intensity -= 0.02f;
            Invoke("bajarLuz", 0.1f);
        }
    }
    private void resetLuz()
    {
        UnityEngine.Rendering.Universal.Light2D luz = luzGlobal.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (luz.intensity < 1 && !bajar)
        {
            luz.intensity += 0.02f;
            Invoke("resetLuz", 0.1f);
        }
    }

    //Metodo que restablece la camara
    public void restartVision()
    {
        cameraController.restartVision();
    }

    public void restartOffset()
    {
        cameraController.restartOffset();
    }
    public void restartShake()
    {
        cameraController.restartShake();
    }

    //Metodo que cambia la vista de la camara
    public void changeLookCamera(string motivo, bool wait)
    {
        //Dentro de la funcion seleccionamos la cantidad de offset a aplicar
        if (motivo == "up")
        {
            cameraController.changeLookCamera(4);
        }
        else if (motivo == "down")
        {
            cameraController.changeLookCamera(-4);
        }/*else if(motivo == "suelo")
        {
            cameraController.changeLookCamera(3);
        }*/
    }

    public void balanceoCamera()
    {
        cameraController.balanceoCamera();
    }

    public void caidaCamera()
    {
        cameraController.caidaCamera();
    }
}


