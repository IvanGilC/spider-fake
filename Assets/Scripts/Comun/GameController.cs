using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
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
    static bool initialized;
    static float numMuertes;
    // Los coleccionables se conservan entre escenas, igual que las muertes.
    static float numColeccionables;

    //Audios
    public AudioClip[] audios;
    private AudioSource controlAudio;
    private ControladorVolumenes volumenes;

    // Los clips se cargan una sola vez. Resources.Load dentro del golpe
    // descomprimia el mp3 en la misma frame y se notaba un retraso al dar
    // dos campanas seguidas.
    private readonly Dictionary<string, AudioClip> clipsCache = new Dictionary<string, AudioClip>();
    private readonly List<Coroutine> sonidosCampanaPendientes = new List<Coroutine>();

    // Start is called before the first frame update
    void Start()
    {
        coche = (GameObject)Resources.Load("Prefabs/CityScene/Vehiculos/Coche", typeof(GameObject));

        GameObject spawn = GameObject.FindGameObjectWithTag("SpawnCoche");
        if (spawn != null)
        {
            spawnCoche = spawn.transform;
        }
        else
        {
            Debug.LogWarning("[GameController] No se encontro ningun objeto con la etiqueta SpawnCoche.");
        }

        luzGlobal = GameObject.Find("LuzGlobal");
        if (luzGlobal == null)
        {
            Debug.LogWarning("[GameController] No se encontro LuzGlobal.");
        }

        minIntensity = 0f;
        cameraController = FindObjectOfType(typeof(CameraController)) as CameraController;
        if (cameraController == null)
        {
            Debug.LogWarning("[GameController] No se encontro CameraController.");
        }

        patronCoches();

        //Las muertes y los coleccionables se conservan entre escenas
        //(CityScene -> FinalBossScene).
        if (!initialized)
        {
            numMuertes = 0;
            initialized = true;
        }

        if (muertes != null)
        {
            muertes.text = numMuertes > 0 ? numMuertes.ToString() : "";
        }

        if (coleccionables != null)
        {
            coleccionables.text = numColeccionables > 0
                ? numColeccionables.ToString()
                : "";
        }

        controlAudio = GetComponent<AudioSource>();
        if (controlAudio == null)
        {
            Debug.LogWarning("[GameController] No hay AudioSource para reproducir los sonidos del juego.");
        }

        volumenes = FindFirstObjectByType<ControladorVolumenes>();

        PrecalentarClipsBoss();
    }

    private void PrecalentarClipsBoss()
    {
        if (SceneManager.GetActiveScene().name != Botones.FinalBossSceneName)
        {
            return;
        }

        ObtenerClip("Sounds/FinalBossScene/campana");
        ObtenerClip("Sounds/FinalBossScene/venom_inicio");
        ObtenerClip("Sounds/FinalBossScene/venom_lostlife");
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void patronCoches()
    {
        if (coche == null || spawnCoche == null)
        {
            return;
        }

        Instantiate(coche, spawnCoche.position, Quaternion.identity);
        Invoke("patronCoches", Random.Range(0.2f,1.5f));
    }

    public void establecerLuz(bool luzBool)
    {
        bajar = luzBool;

        if (luzGlobal == null)
        {
            return;
        }

        Light2D luz = luzGlobal.GetComponent<Light2D>();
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

        Light2D luz = luzGlobal.GetComponent<Light2D>();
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

        Light2D luz = luzGlobal.GetComponent<Light2D>();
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

    //Reinicia los contadores al empezar una partida nueva
    public static void ResetProgress()
    {
        initialized = false;
        numMuertes = 0;
        numColeccionables = 0;
    }

    public void muerteJugador()
    {
        numMuertes++;
        if (muertes != null)
        {
            muertes.text = numMuertes.ToString();
        }

        ejecutarAudio(2, volumenes != null ? volumenes.volumenMuerte : 0.07f);
    }

    public void coleccionableTake()
    {
        numColeccionables++;
        if (coleccionables != null)
        {
            coleccionables.text = numColeccionables.ToString();
        }

        reproducirSonidoComun("coleccionable", volumenes != null ? volumenes.volumenColeccionable : 0.35f);
    }

    public void webConectada()
    {
        reproducirSonidoComun("spidermna_web", volumenes != null ? volumenes.volumenWeb : 0.35f);
    }

    private void reproducirSonidoComun(string nombre, float volumen)
    {
        reproducirRecurso("Sounds/Comun/" + nombre, volumen);
    }

    // La campana suena en cada golpe. El sonido de vida perdida entra antes de
    // que termine la campana, excepto en el ultimo: ahi lo toma VenomControler
    // para encadenarlo con la animacion de derrota.
    public void campanaGolpeada(bool primerToque, bool ultimoToque = false)
    {
        // Con dos golpes rapidos, los sonidos aplazados del primero llegarian
        // encima del segundo. Se descartan y se reprograman desde el ultimo golpe.
        CancelarSonidosCampana();

        //La musica de entrada se sustituye por la de la pelea en el primer golpe.
        if (volumenes == null)
        {
            volumenes = FindFirstObjectByType<ControladorVolumenes>();
        }

        if (volumenes != null)
        {
            // En la campana final se corta la pelea y vuelve el sewer_drain.
            if (ultimoToque)
                volumenes.VolverAMusicaInicio();
            else
                volumenes.ActivarMusicaPelea();
        }

        AudioClip campana = ObtenerClip("Sounds/FinalBossScene/campana");
        reproducirClip(campana, volumenes != null ? volumenes.volumenCampana : 0.5f);

        if (primerToque)
        {
            reproducirClip(
                ObtenerClip("Sounds/FinalBossScene/venom_inicio"),
                volumenes != null ? volumenes.volumenVenomInicio : 0.5f);
        }

        // En la ultima campana VenomControler reproduce venom_lostlife y,
        // cuando termina, encadena los rugidos con su animacion.
        if (!ultimoToque)
        {
            float retraso = campana != null ? campana.length * 0.6f : 0.2f;
            ProgramarSonidoCampana(
                retraso,
                "Sounds/FinalBossScene/venom_lostlife",
                volumenes != null ? volumenes.volumenVenomLostLife : 0.45f);
        }
    }

    private void ProgramarSonidoCampana(float espera, string ruta, float volumen)
    {
        AudioClip clip = ObtenerClip(ruta);
        if (clip == null)
        {
            return;
        }

        sonidosCampanaPendientes.Add(
            StartCoroutine(ReproducirTras(espera, clip, volumen)));
    }

    private void CancelarSonidosCampana()
    {
        for (int i = 0; i < sonidosCampanaPendientes.Count; i++)
        {
            if (sonidosCampanaPendientes[i] != null)
            {
                StopCoroutine(sonidosCampanaPendientes[i]);
            }
        }

        sonidosCampanaPendientes.Clear();
    }

    private IEnumerator ReproducirTras(float espera, AudioClip clip, float volumen)
    {
        yield return new WaitForSeconds(espera);
        reproducirClip(clip, volumen);
    }

    private AudioClip ObtenerClip(string ruta)
    {
        AudioClip clip;
        if (!clipsCache.TryGetValue(ruta, out clip) || clip == null)
        {
            clip = Resources.Load<AudioClip>(ruta);
            clipsCache[ruta] = clip;
        }

        return clip;
    }

    private void reproducirRecurso(string ruta, float volumen)
    {
        AudioClip clip = ObtenerClip(ruta);
        if (clip == null)
        {
            Debug.LogWarning("[GameController] No se encontro " + ruta);
            return;
        }

        reproducirClip(clip, volumen);
    }

    private void reproducirClip(AudioClip clip, float volumen)
    {
        if (clip == null)
        {
            return;
        }

        if (controlAudio == null)
        {
            controlAudio = GetComponent<AudioSource>();
        }

        if (controlAudio == null)
        {
            controlAudio = gameObject.AddComponent<AudioSource>();
        }

        controlAudio.PlayOneShot(clip, volumen);
    }

    public void ejecutarAudio(int indice, float volumen)
    {
        if (controlAudio == null || audios == null || indice < 0 || indice >= audios.Length || audios[indice] == null)
        {
            return;
        }

        controlAudio.PlayOneShot(audios[indice], volumen);
    }
}
