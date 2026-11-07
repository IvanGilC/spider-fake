using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControllerVenom : MonoBehaviour
{
   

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

        if (luzGlobal == null)
        {
            return;
        }

        UnityEngine.Rendering.Universal.Light2D luz = luzGlobal.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (luz == null)
        {
            return;
        }

        if (bajar)
        {
            bajarLuz();
            if (cameraController != null)
            {
                cameraController.menosVision();
            }
        }
        else
        {
            resetLuz();
            if (cameraController != null)
            {
                cameraController.restartVision();
            }
        }
    }

    private void bajarLuz()
    {
        if (luzGlobal == null)
        {
            return;
        }

        UnityEngine.Rendering.Universal.Light2D luz = luzGlobal.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (luz != null && luz.intensity > minIntensity && bajar)
        {
            luz.intensity -= 0.02f;
            Invoke("bajarLuz", 0.1f);
        }
    }
    private void resetLuz()
    {
        if (luzGlobal == null)
        {
            return;
        }

        UnityEngine.Rendering.Universal.Light2D luz = luzGlobal.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (luz != null && luz.intensity < 1 && !bajar)
        {
            luz.intensity += 0.02f;
            Invoke("resetLuz", 0.1f);
        }
    }

    //Metodo que restablece la camara
    public void restartVision()
    {
        if (cameraController != null)
        {
            cameraController.restartVision();
        }
    }

    public void restartOffset()
    {
        if (cameraController != null)
        {
            cameraController.restartOffset();
        }
    }
    public void restartShake()
    {
        if (cameraController != null)
        {
            cameraController.restartShake();
        }
    }

    //Metodo que cambia la vista de la camara
    public void changeLookCamera(string motivo, bool wait)
    {
        if (cameraController == null)
        {
            return;
        }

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
        if (cameraController != null)
        {
            cameraController.balanceoCamera();
        }
    }

    public void caidaCamera()
    {
        if (cameraController != null)
        {
            cameraController.caidaCamera();
        }
    }
}
