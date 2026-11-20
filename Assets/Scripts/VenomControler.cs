using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenomControler : MonoBehaviour
{
    private const int VIDAS_MAX = 6;

    // Índices de ataques para ConfiguracionVida. Los arrays empiezan en 0:
    // 0 = Inundacion
    // 1 = Cascada 1
    // 2 = Cascada 2
    // 3 = Cascada 3
    // 4 = Puno 1
    // 5 = Puno 2
    // 6 = Puno 3
    // 7 = Puno 4
    // 8 = Puno 5
    // 9 = Puno 6
    // 10 = Puno 7
    // 11 = Puno 8
    // 12 = Bola 1
    // 13 = Bola 2
    // 14 = Bola 3
    // 15 = Bola 4
    // 16 = Bola 5
    // 17 = Pincho 1
    // 18 = Pincho 2

    // Posicion de cada grupo dentro de la lista de ataques.
    private const int IDX_INUNDACION = 0;
    private const int IDX_CASCADAS = 1;
    private const int IDX_PUNOS = 4;
    private const int IDX_BOLAS = 12;
    private const int IDX_PINCHOS = 17;

    // Posiciones de los ataques segun el diseno del nivel.
    private static readonly float[] cascadasX = { -1f, 10f, 21f };
    private static readonly float[] punosX = { -3.31f, 0.44f, 4.19f, 7.94f, 11.75f, 15.5f, 19.25f, 23f };
    private static readonly float[] bolasY = { 12f, 9f, 6f, 3f, 0f };

    // Estado compartido con otros scripts (Player, etc.).
    private static int lifes = VIDAS_MAX;
    private static bool startFight = false;
    private static bool startTareas = false;
    public static bool immortality = false;

    private static bool mv_venom = false;
    private static bool mv_venom_defeat = false;
    private static bool victoriaLista = false;

    // Intro: Venom sube a su posicion antes de que empiecen los ataques.
    private static bool introEnMarcha = false;
    private static bool bloqueoJugador = false;

    // El Player lo consulta para no moverse mientras dura la intro.
    public bool JugadorBloqueado
    {
        get { return referenciasOk && bloqueoJugador; }
    }

    [HideInInspector] public Animator animator;
    public GameObject fundido;

    // Spiderman y campana
    public GameObject player;
    public GameObject campana;

    // Venom
    public GameObject venom;
    public GameObject venom_defeat;

    // Ataques
    public GameObject inundacion;
    public GameObject[] cascadas = new GameObject[3];
    public GameObject[] punos = new GameObject[8];
    public GameObject[] bolas = new GameObject[5];
    public GameObject[] pinchos = new GameObject[2];

    [Header("Posiciones")]
    [SerializeField] private Vector2 posInicialCampana = new Vector2(8.5f, -0.5f);
    [SerializeField] private Vector2 posInicialVenom = new Vector2(8.5f, -12f);
    [SerializeField] private Vector2 posFinalVenom = new Vector2(8.5f, -0.5f);
    [SerializeField] private Vector2 posInicialVenomDefeat = new Vector2(22f, -12f);
    [SerializeField] private Vector2 posFinalVenomDefeat = new Vector2(22f, -1f);

    [Header("Velocidades")]
    [SerializeField] private float velocidadVenom = 5f;
    [SerializeField] private float velocidadAtaques = 20f;

    [System.Serializable]
    public class ConfiguracionVida
    {
        [Range(1, VIDAS_MAX)] public int vidasRestantes = 5;

        [Tooltip("Indices: 0 inundacion, 1-3 cascadas, 4-11 punos, 12-16 bolas, 17-18 pinchos")]
        public int[] ataques = { 0, 1 };

        [Min(0.01f)] public float intervaloEntreInicios = 1f;
    }

    [Header("Ataques por vidas restantes (se configura en el Inspector)")]
    [SerializeField]
    private ConfiguracionVida[] configuracionPorVida =
    {
        new ConfiguracionVida { vidasRestantes = 5, ataques = new[] { 0, 1 }, intervaloEntreInicios = 1f },
        new ConfiguracionVida { vidasRestantes = 4, ataques = new[] { 2, 3 }, intervaloEntreInicios = 0.9f },
        new ConfiguracionVida { vidasRestantes = 3, ataques = new[] { 4, 7, 11 }, intervaloEntreInicios = 0.8f },
        new ConfiguracionVida { vidasRestantes = 2, ataques = new[] { 3, 12, 15, 17 }, intervaloEntreInicios = 0.7f },
        new ConfiguracionVida { vidasRestantes = 1, ataques = new[] { 5, 8, 13, 16, 18 }, intervaloEntreInicios = 0.6f }
    };

    [Min(0.01f)][SerializeField] private float duracionAtaque = 3f;

    [Header("Final")]
    [SerializeField] private float esperaVictoria = 5f;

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
    private Coroutine cicloOleada;
    private bool[] volviendo;
    private float[] tiempoRestanteAtaque;

    private Vector3 posInicialPlayer;
    private int indicePatron = 0;
    private bool derrotaIniciada = false;
    private bool victoriaEnMarcha = false;
    private bool referenciasOk = false;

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
        indicePatron = 0;
        derrotaIniciada = false;
        victoriaEnMarcha = false;
    }

    private static void ResetProgress()
    {
        lifes = VIDAS_MAX;
        startFight = false;
        startTareas = false;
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
        {
            return referencia;
        }

        GameObject encontrado = GameObject.Find(nombre);
        if (encontrado != null)
        {
            Debug.LogWarning("[VenomControler] La referencia '" + campo +
                "' no estaba asignada en el Inspector. Se encontro '" + nombre + "' por nombre.");
        }

        return encontrado;
    }

    private GameObject[] ResolverGrupo(GameObject[] grupo, string nombreBase, string campo, int cantidad)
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
        {
            return true;
        }

        Debug.LogError("[VenomControler] Faltan referencias esenciales: " +
            string.Join(", ", faltantes) + ". El combate queda desactivado.");
        return false;
    }

    private static void ComprobarReferencia(
        List<string> faltantes,
        UnityEngine.Object referencia,
        string nombre)
    {
        if (referencia == null)
        {
            faltantes.Add(nombre);
        }
    }

    private static void ComprobarGrupo(List<string> faltantes, GameObject[] grupo, string nombre)
    {
        for (int i = 0; i < grupo.Length; i++)
        {
            ComprobarReferencia(faltantes, grupo[i], nombre + "[" + i + "]");
        }
    }

    // ---------- Inicializacion ----------

    void Start()
    {
        fundido = ResolverReferencia(fundido, "Panel", "fundido");
        animator = fundido != null ? fundido.GetComponent<Animator>() : null;

        player = ResolverReferencia(player, "player 1", "player");
        campana = ResolverReferencia(campana, "Campana_final", "campana");
        venom = ResolverReferencia(venom, "Venom_final", "venom");
        venom_defeat = ResolverReferencia(venom_defeat, "Venom_defeat_final", "venom_defeat");

        inundacion = ResolverReferencia(inundacion, "Ataque_inundacion_final", "inundacion");
        cascadas = ResolverGrupo(cascadas, "Ataque_cascada_final", "cascadas", cascadasX.Length);
        punos = ResolverGrupo(punos, "Ataque_puno_final", "punos", punosX.Length);
        bolas = ResolverGrupo(bolas, "Ataque_bola_final", "bolas", bolasY.Length);
        pinchos = ResolverGrupo(pinchos, "Ataque_pinchos_final", "pinchos", 2);

        if (campana == null)
        {
            Debug.LogWarning("[VenomControler] No se encontro 'Campana_final'; se omite su reposicionamiento.");
        }

        referenciasOk = ValidarReferencias();
        if (!referenciasOk)
        {
            enabled = false;
            return;
        }

        posInicialPlayer = player.transform.position;
        Player jugador = player.GetComponent<Player>();
        if (jugador != null)
        {
            jugador.EstablecerRespawn(posInicialPlayer);
        }

        ConstruirAtaques();
    }

    private void ConstruirAtaques()
    {
        List<Ataque> lista = new List<Ataque>();

        lista.Add(new Ataque(inundacion, new Vector2(9.5f, -5.9f), new Vector2(9.5f, -2f), velocidadAtaques));

        for (int i = 0; i < cascadasX.Length; i++)
        {
            lista.Add(new Ataque(cascadas[i], new Vector2(cascadasX[i], 35f),
                new Vector2(cascadasX[i], 7.5f), velocidadAtaques));
        }

        for (int i = 0; i < punosX.Length; i++)
        {
            lista.Add(new Ataque(punos[i], new Vector2(punosX[i], -15f),
                new Vector2(punosX[i], -1f), velocidadAtaques));
        }

        for (int i = 0; i < bolasY.Length; i++)
        {
            lista.Add(new Ataque(bolas[i], new Vector2(41f, bolasY[i]),
                new Vector2(-22f, bolasY[i]), velocidadAtaques));
        }

        lista.Add(new Ataque(pinchos[0], new Vector2(-17f, 5f),
            new Vector2(-8.7f, 5f), velocidadAtaques));
        lista.Add(new Ataque(pinchos[1], new Vector2(36f, 5f),
            new Vector2(27.8f, 5f), velocidadAtaques));

        ataques = lista.ToArray();
        atacando = new bool[ataques.Length];
        volviendo = new bool[ataques.Length];
        tiempoRestanteAtaque = new float[ataques.Length];
    }

    // ---------- Bucle principal ----------

    void Update()
    {
        if (!referenciasOk || !startFight)
        {
            return;
        }

        if (mv_venom_defeat)
        {
            IniciarDerrota();
            DefeatVenom();
        }

        MoveVenom();

        if (introEnMarcha)
        {
            if (Vector2.Distance(venom.transform.position, posFinalVenom) <= 0.05f)
            {
                introEnMarcha = false;
                bloqueoJugador = false;

                if (!derrotaIniciada && lifes > 0)
                {
                    startTareas = true;
                }
            }

            return;
        }

        if (startTareas)
        {
            startTareas = false;

            if (lifes <= 0)
            {
                IniciarDerrota();
            }
            else
            {
                ActivarOleada();
            }
        }

        MoverAtaques();
    }

    public static void venomRestarVidas()
    {
        if (lifes <= 0)
        {
            return;
        }

        bool primerToque = lifes == VIDAS_MAX;

        lifes--;
        startFight = true;

        if (primerToque)
        {
            mv_venom = true;
            introEnMarcha = true;
            bloqueoJugador = true;
        }
        else
        {
            startTareas = true;
        }

        if (lifes == 0)
        {
            mv_venom_defeat = true;
            immortality = true;
            startTareas = true;
        }
    }

    // ---------- Oleadas ----------

    private void ActivarOleada()
    {
        DetenerCiclo();

        ConfiguracionVida config = ConfiguracionActual;
        if (config == null || config.ataques == null || config.ataques.Length == 0)
        {
            Debug.LogWarning("[VenomControler] No hay ataques configurados para " + lifes + " vidas.");
            return;
        }

        cicloOleada = StartCoroutine(CicloOleada());
    }

    private void DetenerCiclo()
    {
        if (cicloOleada != null)
        {
            StopCoroutine(cicloOleada);
            cicloOleada = null;
        }
    }

    IEnumerator CicloOleada()
    {
        ConfiguracionVida config = ConfiguracionActual;
        int posicion = 0;

        while (!derrotaIniciada && startFight && lifes > 0 && config != null)
        {
            bool hayAtaqueEnCurso = false;

            for (int i = 0; i < atacando.Length; i++)
            {
                hayAtaqueEnCurso |= atacando[i];
            }

            if (hayAtaqueEnCurso)
            {
                yield return null;
                continue;
            }

            int indice = config.ataques[posicion % config.ataques.Length];

            if (indice >= 0 && indice < ataques.Length &&
                !atacando[indice] && !volviendo[indice])
            {
                atacando[indice] = true;
                tiempoRestanteAtaque[indice] = duracionAtaque;
                posicion++;

                yield return new WaitForSeconds(
                    Mathf.Max(0.01f, config.intervaloEntreInicios));
            }
            else
            {
                yield return null;
            }
        }

        cicloOleada = null;
    }

    private void IniciarDerrota()
    {
        if (derrotaIniciada)
        {
            return;
        }

        derrotaIniciada = true;
        mv_venom = false;
        startTareas = false;
        DetenerCiclo();
        TurnToOriginalPositions();
        ReposicionarAtaquesEnInicio();
    }

    public bool PuedeHacerDano()
    {
        return startFight && !immortality && venom != null &&
            Vector2.Distance(venom.transform.position, posFinalVenom) <= 0.1f;
    }

    public static bool PuedeGanar()
    {
        return victoriaLista;
    }

    // ---------- Reinicio ----------

    public void ReiniciarPelea()
    {
        if (!referenciasOk || !PuedeHacerDano())
        {
            return;
        }

        ReiniciarPeleaPorMuerte();
    }

    public void ReiniciarPeleaPorMuerte()
    {
        if (!referenciasOk)
        {
            return;
        }

        if (animator != null)
        {
            animator.Play("fade_Out_In");
        }

        RestartPositions();
    }

    private void RestartPositions()
    {
        if (!referenciasOk)
        {
            return;
        }

        StopAllCoroutines();
        cicloOleada = null;
        ResetProgress();
        indicePatron = 0;
        derrotaIniciada = false;
        victoriaEnMarcha = false;

        TurnToOriginalPositions();

        player.transform.position = posInicialPlayer;
        Player jugador = player.GetComponent<Player>();

        if (jugador != null)
        {
            jugador.ReiniciarEstado();
        }

        PonerPosicion(venom.transform, posInicialVenom);
        PonerPosicion(venom_defeat.transform, posInicialVenomDefeat);
        ReposicionarAtaquesEnInicio();

        if (campana != null)
        {
            PonerPosicion(campana.transform, posInicialCampana);
        }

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

    private void TurnToOriginalPositions()
    {
        for (int i = 0; i < atacando.Length; i++)
        {
            atacando[i] = false;
            volviendo[i] = false;
        }
    }

    private void ReposicionarAtaquesEnInicio()
    {
        for (int i = 0; i < ataques.Length; i++)
        {
            PonerPosicion(ataques[i].objeto.transform, ataques[i].inicio);
        }
    }

    private void MoverAtaques()
    {
        for (int i = 0; i < ataques.Length; i++)
        {
            Ataque ataque = ataques[i];

            if (atacando[i])
            {
                MoverHacia(ataque.objeto.transform, ataque.fin,
                    ataque.velocidad * Time.deltaTime);

                tiempoRestanteAtaque[i] -= Time.deltaTime;

                if (tiempoRestanteAtaque[i] <= 0f ||
                    Vector2.Distance(ataque.objeto.transform.position, ataque.fin) <= 0.02f)
                {
                    atacando[i] = false;
                    volviendo[i] = true;
                }
            }
            else if (volviendo[i])
            {
                MoverHacia(ataque.objeto.transform, ataque.inicio,
                    ataque.velocidad * Time.deltaTime);

                if (Vector2.Distance(ataque.objeto.transform.position, ataque.inicio) <= 0.02f)
                {
                    volviendo[i] = false;
                }
            }
            else
            {
                MoverHacia(ataque.objeto.transform, ataque.inicio,
                    ataque.velocidad * Time.deltaTime);
            }
        }
    }

    private void MoveVenom()
    {
        Vector2 destino = mv_venom ? posFinalVenom : posInicialVenom;
        MoverHacia(venom.transform, destino, velocidadVenom * Time.deltaTime);
    }

    private void DefeatVenom()
    {
        MoverHacia(venom_defeat.transform, posFinalVenomDefeat,
            velocidadVenom * Time.deltaTime);

        if (!victoriaEnMarcha &&
            Vector2.Distance(venom_defeat.transform.position, posFinalVenomDefeat) <= 0.02f)
        {
            victoriaEnMarcha = true;
            StartCoroutine(EsperarVictoria());
        }
    }

    IEnumerator EsperarVictoria()
    {
        yield return new WaitForSeconds(esperaVictoria);

        if (!victoriaLista)
        {
            victoriaLista = true;
            Botones.CargarEscena(Botones.FinalSceneName);
        }
    }
}