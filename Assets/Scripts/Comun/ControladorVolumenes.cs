using UnityEngine;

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

    private void Start()
    {
        AplicarVolumenes();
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

    private static void Asignar(AudioSource fuente, float volumen)
    {
        if (fuente != null)
            fuente.volume = Mathf.Clamp01(volumen);
    }
}
