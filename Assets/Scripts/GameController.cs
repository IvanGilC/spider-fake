using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using TMPro;


public class GameController : MonoBehaviour
{

    GameObject coche;
    Transform spawnCoche;
    GameObject luzGlobal;
    CameraController cameraController;
    float minIntensity;
    bool bajar;
    public TMP_Text muertes, coleccionables;
    float numMuertes, numColeccionables;

    //Audios
    public AudioClip[] audios;
    private AudioSource controlAudio;

    // Start is called before the first frame update
    void Start()
    {
        coche = (GameObject)Resources.Load("Prefabs/Coche", typeof(GameObject));
        spawnCoche = GameObject.FindGameObjectWithTag("SpawnCoche").transform;
        luzGlobal = GameObject.Find("LuzGlobal");
        minIntensity = 0f;
        cameraController = FindObjectOfType(typeof(CameraController)) as CameraController;
        patronCoches();
        numMuertes = 0;
        numColeccionables = 0;
        muertes.text = "";
        coleccionables.text = "";

        controlAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void patronCoches()
    {
        Instantiate(coche, spawnCoche.position, Quaternion.identity);
        Invoke("patronCoches", Random.Range(0.2f,1.5f));
    }

    public void establecerLuz(bool luzBool)
    {
        bajar = luzBool;
        Light2D luz = luzGlobal.GetComponent<Light2D>();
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
        Light2D luz = luzGlobal.GetComponent<Light2D>();
        if(luz.intensity > minIntensity && bajar)
        {
            luz.intensity -= 0.02f;
            Invoke("bajarLuz", 0.1f);
        }
    }
    private void resetLuz()
    {
        Light2D luz = luzGlobal.GetComponent<Light2D>();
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

    public void muerteJugador()
    {
        numMuertes++;
        muertes.text = numMuertes.ToString();
        ejecutarAudio(2, 0.07f);
    }

    public void coleccionableTake()
    {
        numColeccionables++;
        coleccionables.text = numColeccionables.ToString();
        ejecutarAudio(1, 0.05f);
    }

    public void ejecutarAudio(int indice, float volumen)
    {
        controlAudio.PlayOneShot(audios[indice], volumen);
    }
}

