using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

public class VenomControler : MonoBehaviour
{
    public const int VIDAS_MAX = 6;

    // Posiciones de cada grupo en la lista de ataques.
    private const int IDX_INUNDACION = 0;
    private const int IDX_CASCADAS = 1;
    private const int IDX_PUNOS = 4;
    private const int IDX_BOLAS = 12;
    private const int IDX_PINCHOS = 17;

    // Posiciones de los ataques seg�n el dise�o del nivel.
    private static readonly float[] cascadasX = { -1f, 10f, 21f };
    private static readonly float[] punosX =
        { -3.31f, 0.44f, 4.19f, 7.94f, 11.75f, 15.5f, 19.25f, 23f };
    private static readonly float[] bolasY = { 12f, 9f, 6f, 3f, 0f };

    // Estado compartido con otros scripts.
    private static int lifes = VIDAS_MAX;
    private static bool startFight = false;
    public static bool immortality = false;

    private static bool mv_venom = false;
    private static bool mv_venom_defeat = false;
    private static bool victoriaLista = false;

    // Intro: Venom sube a su posici�n antes de que empiecen los ataques.
    private static bool introEnMarcha = false;
    private static bool bloqueoJugador = false;

    // El Player consulta esto para no moverse durante la intro.
    public bool JugadorBloqueado
    {
        get { return referenciasOk && bloqueoJugador; }
    }

    [HideInInspector] public Animator animator;
    public GameObject fundido;

    // Spiderman y campana.
    public GameObject player;
    public GameObject campana;

    // Venom.
    public GameObject venom;
    public GameObject venom_defeat;

    // Objetos de los ataques.
    public GameObject inundacion;
    public GameObject[] cascadas = new GameObject[3];
    public GameObject[] punos = new GameObject[8];
    public GameObject[] bolas = new GameObject[5];
    public GameObject[] pinchos = new GameObject[2];

    // Camara de la escena: se limita el seguimiento para que Venom no salga
    // del encuadre cuando el jugador se columpia hacia los ganchos altos.
    private CinemachineVirtualCamera camaraPelea;
    private CinemachineFramingTransposer encuadreCamara;

    [Header("Posiciones")]
    [SerializeField] private Vector2 posInicialCampana = new Vector2(8.5f, -0.5f);
    [SerializeField] private Vector2 posInicialVenom = new Vector2(8.5f, -12f);
    [SerializeField] private Vector2 posFinalVenom = new Vector2(8.5f, -0.5f);
    [SerializeField] private Vector2 posInicialVenomDefeat = new Vector2(8.5f, -12f);
    [SerializeField] private Vector2 posFinalVenomDefeat = new Vector2(8.5f, -1f);

    [Header("Velocidades")]
    [SerializeField] private float velocidadVenom = 5f;
    [SerializeField] private float velocidadAtaques = 20f;

    [System.Serializable]
    public class ConfiguracionVida
    {
        [Range(1, VIDAS_MAX)]
        public int vidasRestantes = 5;

        [Tooltip("�ndices: 0 inundaci�n, 1-3 cascadas, 4-11 pu�os, 12-16 bolas, 17-18 pinchos")]
        public int[] ataques = { 0, 1 };

        [Min(0f)]
        public float intervaloEntreInicios = 1f;
    }

    [Header("Ataques permitidos por vidas restantes")]
    [SerializeField]
    private ConfiguracionVida[] configuracionPorVida =
    {
        new ConfiguracionVida
        {
            vidasRestantes = 5,
            ataques = new[] { 4, 5, 6, 7, 8, 9, 10, 11},
            intervaloEntreInicios = 1f
        },
        new ConfiguracionVida
        {
            vidasRestantes = 4,
            ataques = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11},
            intervaloEntreInicios = 0.9f
        },
        new ConfiguracionVida
        {
            vidasRestantes = 3,
            ataques = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 17, 18 },
            intervaloEntreInicios = 0.8f
        },
        new ConfiguracionVida
        {
            vidasRestantes = 2,
            ataques = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 },
            intervaloEntreInicios = 0.7f
        },
        new ConfiguracionVida
        {
            vidasRestantes = 1,
            ataques = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 },
            intervaloEntreInicios = 0.6f
        }
    };

    [Header("Duración de cada ataque antes de retroceder")]
    [Tooltip("Índices: 0 inundación; 1-3 cascadas; 4-11 puños; 12-16 bolas; 17-18 pinchos")]
    [SerializeField]
    private float[] duracionesPorAtaque =
    {
        2.5f,                       // 0 inundación
        4f, 4f, 4f,                 // 1-3 cascadas
        0.75f, 0.75f, 0.75f, 0.75f, // 4-7 puños
        0.75f, 0.75f, 0.75f, 0.75f, // 8-11 puños
        3f, 3f, 3f, 3f, 3f,         // 12-16 bolas
        2.5f, 2.5f                  // 17-18 pinchos
    };

    [Header("Concurrencia")]
    [Tooltip("Máximo de ataques activos a la vez. Cuenta desde que se inician hasta que vuelven a su posición inicial.")]
    [Min(1)]
    [SerializeField] private int maxAtaquesSimultaneos = 1;

    [Header("Final: animacion de derrota")]
    [Tooltip("Altura del Venom grande en la que solo se ve la cabeza.")]
    [SerializeField] private float alturaSoloCabeza = -9.5f;
    [Tooltip("Cuanto vuelve a subir antes de caer del todo.")]
    [SerializeField] private float alturaRebote = 1.5f;
    [SerializeField] private float velocidadBajadaLenta = 1.4f;
    [SerializeField] private float velocidadSubida = 2.2f;
    [SerializeField] private float velocidadBajadaFinal = 4f;

    private class Ataque
    {
        public readonly GameObject objeto;
        public readonly Vector2 inicio;
        public readonly Vector2 fin;
        public readonly float velocidad;

        public Ataque(GameObject objeto, Vector2 inicio, Vector2 fin, float velocidad)
        {
            this.objeto = objeto;
            this.inicio = inicio;
            this.fin = fin;
            this.velocidad = velocidad;
        }
    }

    private Ataque[] ataques;
    private bool[] atacando;
    private bool[] volviendo;
    private float[] tiempoRestanteAtaque;

    // Timeout global entre inicios de ataque. Mientras no expire, ninguna
    // zona puede iniciar un ataque, ni siquiera de otro indice.
    private float proximoInicioPermitidoEn;

    private Vector3 posInicialPlayer;
    private bool derrotaIniciada;
    private bool victoriaEnMarcha;
    private bool referenciasOk;

    private enum FaseDerrota
    {
        Ninguna,
        EsperandoLostLife,
        BajandoCabeza,
        Subiendo,
        BajandoFinal,
        SubiendoPequeno,
        EsperandoToque
    }

    private FaseDerrota faseDerrota = FaseDerrota.Ninguna;
    private AudioSource audioDerrota;
    private AudioClip clipLostLife;
    private AudioClip clipDeathSound;
    private ControladorVolumenes volumenes;

    private ConfiguracionVida ConfiguracionActual
    {
        get
        {
            for (int i = 0; i < configuracionPorVida.Length; i++)
            {
                if (configuracionPorVida[i] != null &&
                    configuracionPorVida[i].vidasRestantes == lifes)
                {
                    return configuracionPorVida[i];
                }
            }

            return null;
        }
    }

    private void Awake()
    {
        ResetProgress();
        derrotaIniciada = false;
        victoriaEnMarcha = false;
    }

    private static void ResetProgress()
    {
        lifes = VIDAS_MAX;
        startFight = false;
        mv_venom = false;
        mv_venom_defeat = false;
        immortality = false;
        victoriaLista = false;
        introEnMarcha = false;
        bloqueoJugador = false;
    }

    // ---------- Referencias ----------

    private GameObject ResolverReferencia(GameObject referencia, string nombre, string campo)
    {
        if (referencia != null)
            return referencia;

        GameObject encontrado = GameObject.Find(nombre);

        if (encontrado != null)
        {
            Debug.LogWarning(
                "[VenomControler] La referencia '" + campo +
                "' no estaba asignada. Se encontr� '" + nombre + "'.");
        }

        return encontrado;
    }

    private GameObject[] ResolverGrupo(
        GameObject[] grupo, string nombreBase, string campo, int cantidad)
    {
        System.Array.Resize(ref grupo, cantidad);

        for (int i = 0; i < cantidad; i++)
        {
            string nombre = i == 0 ? nombreBase : nombreBase + " (" + i + ")";
            grupo[i] = ResolverReferencia(grupo[i], nombre, campo + "[" + i + "]");
        }

        return grupo;
    }

    private bool ValidarReferencias()
    {
        List<string> faltantes = new List<string>();

        ComprobarReferencia(faltantes, fundido, "fundido");
        ComprobarReferencia(faltantes, animator, "fundido (Animator)");
        ComprobarReferencia(faltantes, player, "player");
        ComprobarReferencia(faltantes, venom, "venom");
        ComprobarReferencia(faltantes, venom_defeat, "venom_defeat");
        ComprobarReferencia(faltantes, inundacion, "inundacion");
        ComprobarGrupo(faltantes, cascadas, "cascadas");
        ComprobarGrupo(faltantes, punos, "punos");
        ComprobarGrupo(faltantes, bolas, "bolas");
        ComprobarGrupo(faltantes, pinchos, "pinchos");

        if (faltantes.Count == 0)
            return true;

        Debug.LogError(
            "[VenomControler] Faltan referencias esenciales: " +
            string.Join(", ", faltantes) +
            ". El combate queda desactivado.");

        return false;
    }

    private static void ComprobarReferencia(
        List<string> faltantes,
        UnityEngine.Object referencia,
        string nombre)
    {
        if (referencia == null)
            faltantes.Add(nombre);
    }

    private static void ComprobarGrupo(
        List<string> faltantes,
        GameObject[] grupo,
        string nombre)
    {
        for (int i = 0; i < grupo.Length; i++)
            ComprobarReferencia(faltantes, grupo[i], nombre + "[" + i + "]");
    }

    // ---------- Inicializaci�n ----------

    private void Start()
    {
        camaraPelea = FindFirstObjectByType<CinemachineVirtualCamera>();
        if (camaraPelea != null)
            encuadreCamara = camaraPelea.GetCinemachineComponent<CinemachineFramingTransposer>();

        audioDerrota = GetComponent<AudioSource>();
        if (audioDerrota == null)
            audioDerrota = gameObject.AddComponent<AudioSource>();
        audioDerrota.playOnAwake = false;
        audioDerrota.loop = false;
        clipLostLife = Resources.Load<AudioClip>("Sounds/FinalBossScene/venom_lostlife");
        clipDeathSound = Resources.Load<AudioClip>("Sounds/FinalBossScene/death_sound");
        volumenes = FindFirstObjectByType<ControladorVolumenes>();

        fundido = ResolverReferencia(fundido, "Panel", "fundido");
        animator = fundido != null ? fundido.GetComponent<Animator>() : null;

        player = ResolverReferencia(player, "player 1", "player");
        campana = ResolverReferencia(campana, "Campana_final", "campana");
        venom = ResolverReferencia(venom, "Venom_final", "venom");
        venom_defeat = ResolverReferencia(
            venom_defeat, "Venom_defeat_final", "venom_defeat");

        inundacion = ResolverReferencia(
            inundacion, "Ataque_inundacion_final", "inundacion");
        cascadas = ResolverGrupo(
            cascadas, "Ataque_cascada_final", "cascadas", cascadasX.Length);
        punos = ResolverGrupo(
            punos, "Ataque_puno_final", "punos", punosX.Length);
        bolas = ResolverGrupo(
            bolas, "Ataque_bola_final", "bolas", bolasY.Length);
        pinchos = ResolverGrupo(
            pinchos, "Ataque_pinchos_final", "pinchos", 2);

        if (campana == null)
            Debug.LogWarning("[VenomControler] No se encontr� 'Campana_final'.");

        referenciasOk = ValidarReferencias();

        if (!referenciasOk)
        {
            enabled = false;
            return;
        }

        posInicialPlayer = player.transform.position;

        Player jugador = player.GetComponent<Player>();
        if (jugador != null)
            jugador.EstablecerRespawn(posInicialPlayer);

        ConstruirAtaques();
    }

    private void ConstruirAtaques()
    {
        List<Ataque> lista = new List<Ataque>();

        lista.Add(new Ataque(
            inundacion,
            new Vector2(9.5f, -5.9f),
            new Vector2(9.5f, -2f),
            velocidadAtaques));

        for (int i = 0; i < cascadasX.Length; i++)
        {
            lista.Add(new Ataque(
                cascadas[i],
                new Vector2(cascadasX[i], 35f),
                new Vector2(cascadasX[i], 7.5f),
                velocidadAtaques));
        }

        for (int i = 0; i < punosX.Length; i++)
        {
            lista.Add(new Ataque(
                punos[i],
                new Vector2(punosX[i], -15f),
                new Vector2(punosX[i], -1f),
                velocidadAtaques));
        }

        for (int i = 0; i < bolasY.Length; i++)
        {
            lista.Add(new Ataque(
                bolas[i],
                new Vector2(41f, bolasY[i]),
                new Vector2(-22f, bolasY[i]),
                velocidadAtaques));
        }

        lista.Add(new Ataque(
            pinchos[0],
            new Vector2(-17f, 5f),
            new Vector2(-8.7f, 5f),
            velocidadAtaques));

        lista.Add(new Ataque(
            pinchos[1],
            new Vector2(36f, 5f),
            new Vector2(27.8f, 5f),
            velocidadAtaques));

        ataques = lista.ToArray();
        atacando = new bool[ataques.Length];
        volviendo = new bool[ataques.Length];
        tiempoRestanteAtaque = new float[ataques.Length];
    }

    // ---------- Bucle principal ----------

    private void Update()
    {
        if (!referenciasOk || !startFight)
            return;

        if (mv_venom_defeat)
        {
            IniciarDerrota();
            ActualizarDerrota();
        }
        else
        {
            MoveVenom();
        }

        LimitarEncuadreCamara();

        if (introEnMarcha)
        {
            if (Vector2.Distance(venom.transform.position, posFinalVenom) <= 0.05f)
            {
                introEnMarcha = false;
                bloqueoJugador = false;
            }

            return;
        }

        if (mv_venom_defeat)
            return;

        MoverAtaques();
    }

    public static void venomRestarVidas()
    {
        if (lifes <= 0)
            return;

        bool primerToque = lifes == VIDAS_MAX;
        lifes--;
        startFight = true;

        if (primerToque)
        {
            mv_venom = true;
            introEnMarcha = true;
            bloqueoJugador = true;
        }
        if (lifes == 0)
        {
            mv_venom_defeat = true;
            immortality = true;
        }
    }

    // ---------- Activaci�n por zonas ----------

    private int ObtenerAtaquesActivos()
    {
        if (atacando == null)
            return 0;

        int activos = 0;
        for (int i = 0; i < atacando.Length; i++)
        {
            if (atacando[i] || volviendo[i])
                activos++;
        }
        return activos;
    }

    private float ObtenerDuracionAtaque(int indice)
    {
        if (duracionesPorAtaque == null ||
            indice < 0 ||
            indice >= duracionesPorAtaque.Length)
        {
            return 3f;
        }

        return Mathf.Max(0.01f, duracionesPorAtaque[indice]);
    }
    public float ObtenerTimeoutActivacion()
    {
        ConfiguracionVida config = ConfiguracionActual;

        if (config == null)
            return 0f;

        return Mathf.Max(0f, config.intervaloEntreInicios);
    }

    // Lo llama ZonaActivacionAtaque mientras el jugador está dentro de la zona.
    // El controlador aplica un timeout global: mientras no expire, no se inicia
    // ningún ataque, aunque sea de otra zona y aunque el anterior siga en movimiento.
    public void IntentarActivarAtaque(int indiceAtaque)
    {
        if (!referenciasOk ||
            !startFight ||
            introEnMarcha ||
            derrotaIniciada ||
            lifes <= 0)
        {
            return;
        }

        ConfiguracionVida config = ConfiguracionActual;

        if (config == null || config.ataques == null)
            return;

        bool ataquePermitido = false;

        for (int i = 0; i < config.ataques.Length; i++)
        {
            if (config.ataques[i] == indiceAtaque)
            {
                ataquePermitido = true;
                break;
            }
        }

        if (!ataquePermitido ||
            indiceAtaque < 0 ||
            indiceAtaque >= ataques.Length)
        {
            return;
        }

        // El timeout global limita los inicios, independientemente de cuántos
        // ataques sigan en movimiento.
        if (Time.time < proximoInicioPermitidoEn)
            return;

        // Límite configurable de ataques simultáneos. Cuenta también los que
        // están regresando: hasta que no vuelven a inicio, no se liberan.
        if (ObtenerAtaquesActivos() >= Mathf.Max(1, maxAtaquesSimultaneos))
            return;

        // No relanzar el mismo ataque mientras sale o regresa.
        if (atacando[indiceAtaque] || volviendo[indiceAtaque])
            return;

        atacando[indiceAtaque] = true;
        tiempoRestanteAtaque[indiceAtaque] = ObtenerDuracionAtaque(indiceAtaque);
        proximoInicioPermitidoEn = Time.time + ObtenerTimeoutActivacion();
    }

    private void IniciarDerrota()
    {
        if (derrotaIniciada)
            return;

        derrotaIniciada = true;

        // Primero venom_lostlife; cuando termine empezara la bajada con el rugido.
        faseDerrota = FaseDerrota.EsperandoLostLife;
        ReproducirSonidoDerrota(
            clipLostLife,
            volumenes != null ? volumenes.volumenVenomLostLife : 0.45f);

        // El Venom grande arranca desde arriba, aunque la intro aun no hubiera
        // terminado, para que la bajada siempre empiece desde el mismo sitio.
        introEnMarcha = false;
        bloqueoJugador = false;
        mv_venom = false;

        if (venom != null)
        {
            venom.SetActive(true);
            PonerPosicion(venom.transform, posFinalVenom);
        }

        proximoInicioPermitidoEn = 0f;

        for (int i = 0; i < atacando.Length; i++)
        {
            atacando[i] = false;
            volviendo[i] = false;
        }

        ReposicionarAtaquesEnInicio();
    }

    public bool PuedeHacerDano()
    {
        return startFight &&
            !immortality &&
            venom != null &&
            Vector2.Distance(venom.transform.position, posFinalVenom) <= 0.1f;
    }

    public static bool PuedeGanar()
    {
        return victoriaLista;
    }

    // ---------- Reinicio ----------

    //Al morir el jugador solo se acompaña el respawn con el fundido.
    //Se mantienen las vidas de Venom, la fase actual y los ataques en curso.
    public void ReaccionarMuerteJugador()
    {
        if (!referenciasOk)
            return;

        if (animator != null)
            animator.Play("fade_Out_In");
    }

    //Reinicio completo manual (por ejemplo, al tocar el cuerpo de Venom).
    public void ReiniciarPelea()
    {
        if (!referenciasOk || !PuedeHacerDano())
            return;

        ReiniciarPeleaCompleta();
    }

    public void ReiniciarPeleaCompleta()
    {
        if (!referenciasOk)
            return;

        if (animator != null)
            animator.Play("fade_Out_In");

        RestartPositions();
    }

    private void RestartPositions()
    {
        if (!referenciasOk)
            return;

        StopAllCoroutines();
        ResetProgress();

        derrotaIniciada = false;
        victoriaEnMarcha = false;
        faseDerrota = FaseDerrota.Ninguna;
        proximoInicioPermitidoEn = 0f;

        if (audioDerrota != null)
            audioDerrota.Stop();

        if (volumenes != null)
            volumenes.VolverAMusicaInicio();

        for (int i = 0; i < atacando.Length; i++)
        {
            atacando[i] = false;
            volviendo[i] = false;
        }

        player.transform.position = posInicialPlayer;

        Player jugador = player.GetComponent<Player>();
        if (jugador != null)
            jugador.ReiniciarEstado();

        if (venom != null)
            venom.SetActive(true);

        PonerPosicion(venom.transform, posInicialVenom);
        PonerPosicion(venom_defeat.transform, posInicialVenomDefeat);
        ReposicionarAtaquesEnInicio();

        if (campana != null)
            PonerPosicion(campana.transform, posInicialCampana);

        CampanaControler.RestartPosition();
    }

    // ---------- Movimiento ----------

    private static void PonerPosicion(Transform t, Vector2 posicion)
    {
        t.position = new Vector3(posicion.x, posicion.y, t.position.z);
    }

    private static void MoverHacia(Transform t, Vector2 destino, float paso)
    {
        Vector3 actual = t.position;
        Vector2 nueva = Vector2.MoveTowards(actual, destino, paso);
        t.position = new Vector3(nueva.x, nueva.y, actual.z);
    }

    private void ReposicionarAtaquesEnInicio()
    {
        for (int i = 0; i < ataques.Length; i++)
            PonerPosicion(ataques[i].objeto.transform, ataques[i].inicio);
    }

    private void MoverAtaques()
    {
        for (int i = 0; i < ataques.Length; i++)
        {
            Ataque ataque = ataques[i];

            if (atacando[i])
            {
                MoverHacia(
                    ataque.objeto.transform,
                    ataque.fin,
                    ataque.velocidad * Time.deltaTime);

                tiempoRestanteAtaque[i] -= Time.deltaTime;

                // La duración configurada manda: el ataque no retrocede hasta que
                // se agota, aunque ya haya llegado a su posición final.
                if (tiempoRestanteAtaque[i] <= 0f)
                {
                    atacando[i] = false;
                    volviendo[i] = true;
                }
            }
            else if (volviendo[i])
            {
                MoverHacia(
                    ataque.objeto.transform,
                    ataque.inicio,
                    ataque.velocidad * Time.deltaTime);

                if (Vector2.Distance(ataque.objeto.transform.position, ataque.inicio) <= 0.02f)
                    volviendo[i] = false;
            }
            else
            {
                MoverHacia(
                    ataque.objeto.transform,
                    ataque.inicio,
                    ataque.velocidad * Time.deltaTime);
            }
        }
    }

    private void LimitarEncuadreCamara()
    {
        if (camaraPelea == null || encuadreCamara == null || camaraPelea.Follow == null)
            return;

        // La camara sigue al jugador y, al columpiarse en los ganchos altos,
        // Venom (abajo) se salia del encuadre. Se aleja un poco la camara y se
        // centra entre el suelo y el jugador para que sigan viéndose los dos.
        float alturaJugador = camaraPelea.Follow.position.y;
        Camera camara = Camera.main;
        float fov = camara != null && camara.fieldOfView > 0f ? camara.fieldOfView : 60f;
        float tangente = Mathf.Tan(fov * Mathf.Deg2Rad * 0.5f);

        float distancia = Mathf.Max(
            10f, (alturaJugador + 1f) / (2f * tangente) * 1.05f);
        encuadreCamara.m_CameraDistance = Mathf.Min(distancia, 16f);

        float centro = (alturaJugador - 1f) * 0.5f;
        encuadreCamara.m_TrackedObjectOffset.y = Mathf.Min(0f, centro - alturaJugador);
    }

    private void MoveVenom()
    {
        Vector2 destino = mv_venom ? posFinalVenom : posInicialVenom;
        MoverHacia(venom.transform, destino, velocidadVenom * Time.deltaTime);
    }

    // Secuencia de derrota guiada por el estado de la animacion y del audio,
    // no por temporizadores. El pequeño solo se puede tocar cuando ya ha subido.
    private void ActualizarDerrota()
    {
        if (venom == null || venom_defeat == null)
            return;

        switch (faseDerrota)
        {
            case FaseDerrota.EsperandoLostLife:
                if (audioDerrota == null || !audioDerrota.isPlaying)
                {
                    faseDerrota = FaseDerrota.BajandoCabeza;
                    ReproducirRugido();
                }
                break;

            case FaseDerrota.BajandoCabeza:
                MoverAlturaVenom(
                    alturaSoloCabeza, velocidadBajadaLenta * Time.deltaTime);
                if (venom.transform.position.y <= alturaSoloCabeza)
                {
                    PonerAlturaVenom(alturaSoloCabeza);
                    ReproducirRugido();
                    faseDerrota = FaseDerrota.Subiendo;
                }
                break;

            case FaseDerrota.Subiendo:
                MoverAlturaVenom(
                    alturaSoloCabeza + alturaRebote, velocidadSubida * Time.deltaTime);
                if (venom.transform.position.y >= alturaSoloCabeza + alturaRebote)
                {
                    PonerAlturaVenom(alturaSoloCabeza + alturaRebote);
                    // No se reinicia el rugido: sigue sonando el que acaba de ejecutar.
                    faseDerrota = FaseDerrota.BajandoFinal;
                }
                break;

            case FaseDerrota.BajandoFinal:
                MoverAlturaVenom(
                    posInicialVenom.y, velocidadBajadaFinal * Time.deltaTime);
                if (venom.transform.position.y <= posInicialVenom.y)
                {
                    PonerAlturaVenom(posInicialVenom.y);
                    venom.SetActive(false);
                    faseDerrota = FaseDerrota.SubiendoPequeno;
                }
                break;

            case FaseDerrota.SubiendoPequeno:
                MoverHacia(
                    venom_defeat.transform,
                    posFinalVenomDefeat,
                    velocidadVenom * Time.deltaTime);
                if (Vector2.Distance(
                        venom_defeat.transform.position,
                        posFinalVenomDefeat) <= 0.02f)
                {
                    victoriaEnMarcha = true;
                    victoriaLista = true;
                    faseDerrota = FaseDerrota.EsperandoToque;
                }
                break;
        }
    }

    private void MoverAlturaVenom(float alturaDestino, float paso)
    {
        Vector3 posicion = venom.transform.position;
        float altura = Mathf.MoveTowards(posicion.y, alturaDestino, paso);
        venom.transform.position = new Vector3(posicion.x, altura, posicion.z);
    }

    private void PonerAlturaVenom(float altura)
    {
        Vector3 posicion = venom.transform.position;
        venom.transform.position = new Vector3(posicion.x, altura, posicion.z);
    }

    private void ReproducirRugido()
    {
        ReproducirSonidoDerrota(
            clipDeathSound,
            volumenes != null ? volumenes.volumenDeathSound : 0.5f);
    }

    private void ReproducirSonidoDerrota(AudioClip clip, float volumen)
    {
        if (audioDerrota == null || clip == null)
            return;

        audioDerrota.Stop();
        audioDerrota.clip = clip;
        audioDerrota.volume = Mathf.Clamp01(volumen);
        audioDerrota.Play();
    }
}