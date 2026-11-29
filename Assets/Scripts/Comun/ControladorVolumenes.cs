using UnityEngine;
using UnityEngine.SceneManagement;

// Objeto por escena que centraliza TODOS los volúmenes: música/ambiente,
// efectos del GameController y audio del jugador.
public class ControladorVolumenes : MonoBehaviour
{
    [Header("Música y ambiente de la escena")]
    [SerializeField] private AudioSource musicaPrincipal;
    [SerializeField] private AudioSource musicaSecundaria;
    [SerializeField] private AudioSource ambiente;

    [Range(0f, 1f)] [SerializeField] private float volumenMusicaPrincipal = 1f;
    [Range(0f, 1f)] [SerializeField] private float volumenMusicaSecundaria = 1f;
    [Range(0f, 1f)] [SerializeField] private float volumenAmbiente = 1f;

    [Header("FinalBossScene: música antes de tocar la campana")]
    [Tooltip("Si está vacío se carga Sounds/FinalBossScene/sewer_drain desde Resources.")]
    [SerializeField] private AudioClip musicaAntesCampana;
    [Range(0f, 1f)] [SerializeField] private float volumenMusicaAntesCampana = 0.2f;

    [Header("Maestro de efectos (AudioSource del GameController)")]
    [SerializeField] private AudioSource efectosMaestro;

    [Range(0f, 1f)] [SerializeField] private float volumenEfectosMaestro = 1f;

    [Header("Efectos compartidos")]
    [Range(0f, 1f)] public float volumenColeccionable = 0.35f;
    [Range(0f, 1f)] public float volumenWeb = 0.35f;
    [Range(0f, 1f)] public float volumenMuerte = 0.07f;
    [Range(0f, 1f)] public float volumenCheckpoint = 0.05f;
    [Range(0f, 1f)] public float volumenBocina = 0.03f;
    [Range(0f, 1f)] public float volumenCorrer = 0.3f;

    [Header("Efectos FinalBossScene")]
    [Range(0f, 1f)] public float volumenCampana = 0.5f;
    [Range(0f, 1f)] public float volumenVenomInicio = 0.5f;
    [Range(0f, 1f)] public float volumenVenomLostLife = 0.45f;
    [Range(0f, 1f)] public float volumenDeathSound = 0.5f;

    private AudioClip musicaBossOriginal;
    private bool musicaBossActiva;

    private void Awake()
    {
        //En la escena del jefe se impide que arranque la música de pelea sola,
        //incluso si el AudioSource sigue con Play On Awake activo en la escena.
        if (SceneManager.GetActiveScene().name == Botones.FinalBossSceneName &&
            musicaPrincipal != null)
        {
            musicaPrincipal.playOnAwake = false;
            musicaPrincipal.Stop();
        }
    }

    private void Start()
    {
        AplicarVolumenes();
        IniciarMusicaEscena();
    }

    private void OnValidate()
    {
        AplicarVolumenes();
    }

    public void AplicarVolumenes()
    {
        Asignar(musicaPrincipal, volumenMusicaPrincipal);
        Asignar(musicaSecundaria, volumenMusicaSecundaria);
        Asignar(ambiente, volumenAmbiente);
        Asignar(efectosMaestro, volumenEfectosMaestro);
    }

    //En FinalBossScene suena solo sewer_drain hasta que se toca la campana.
    private void IniciarMusicaEscena()
    {
        if (musicaPrincipal == null ||
            SceneManager.GetActiveScene().name != Botones.FinalBossSceneName)
        {
            return;
        }

        musicaBossOriginal = musicaPrincipal.clip;
        VolverAMusicaInicio();
    }

    //Lo llama el GameController al golpear la campana final: para la musica de
    //pelea y vuelve el ruido de alcantarilla, tambien en bucle. Es idempotente.
    public void VolverAMusicaInicio()
    {
        if (musicaPrincipal == null ||
            SceneManager.GetActiveScene().name != Botones.FinalBossSceneName)
        {
            return;
        }

        AudioClip intro = musicaAntesCampana != null
            ? musicaAntesCampana
            : Resources.Load<AudioClip>("Sounds/FinalBossScene/sewer_drain");

        if (intro == null)
        {
            Debug.LogWarning("[ControladorVolumenes] No se encontró sewer_drain.");
            ActivarMusicaPelea();
            return;
        }

        if (musicaBossActiva && musicaPrincipal.clip == intro)
        {
            return;
        }

        musicaPrincipal.Stop();
        musicaPrincipal.clip = intro;
        musicaPrincipal.loop = true;
        musicaPrincipal.volume = Mathf.Clamp01(volumenMusicaAntesCampana);
        musicaPrincipal.Play();
        musicaBossActiva = false;
    }

    //Lo llama el GameController al golpear la campana: termina sewer_drain
    //y empieza la música de la pelea. Es idempotente.
    public void ActivarMusicaPelea()
    {
        if (musicaPrincipal == null || musicaBossActiva ||
            SceneManager.GetActiveScene().name != Botones.FinalBossSceneName)
        {
            return;
        }

        AudioClip boss = musicaBossOriginal != null
            ? musicaBossOriginal
            : Resources.Load<AudioClip>("Sounds/FinalBossScene/Final Boss");

        if (boss == null)
        {
            Debug.LogWarning("[ControladorVolumenes] No se encontró la música del jefe.");
            return;
        }

        musicaPrincipal.Stop();
        musicaPrincipal.clip = boss;
        musicaPrincipal.loop = true;
        musicaPrincipal.volume = Mathf.Clamp01(volumenMusicaPrincipal);
        musicaPrincipal.Play();
        musicaBossActiva = true;
    }

    private static void Asignar(AudioSource fuente, float volumen)
    {
        if (fuente != null)
            fuente.volume = Mathf.Clamp01(volumen);
    }
}
