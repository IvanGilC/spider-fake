using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenomControler : MonoBehaviour
{
    [HideInInspector] public Animator animator;
    public GameObject fundido;

    private static int lifes = 6;
    private static bool startFight = false;
    private static bool startTareas = false;
    public static bool immortality = false;

    private static bool mv_venom = false;
    private static bool mv_venom_defeat = false;
    private static bool victoriaLista = false;

    //Intro: Venom sube a su posicion antes de que empiecen los ataques.
    private static bool introEnMarcha = false;
    private static bool bloqueoJugador = false;

    //El Player lo consulta para no moverse mientras dura la intro.
    public bool JugadorBloqueado
    {
        get { return referenciasOk && bloqueoJugador; }
    }

    //Secuencia fija de ataques. Cada oleada usa los siguientes indices de esta lista.
    //0 inundacion, 1-3 cascadas, 4-11 punos, 12-16 bolas, 17-18 pinchos.
    private static readonly int[] patronAtaques = new int[]
    {
        0,                  //Oleada 1 (5 vidas): inundacion
        1, 2,               //Oleada 2 (4 vidas): cascadas 1 y 2
        4, 7, 11,           //Oleada 3 (3 vidas): punos 1, 4 y 8
        3, 12, 15, 17,      //Oleada 4 (2 vidas): cascada 3, bolas 1 y 4, pincho 1
        5, 8, 13, 16, 18    //Oleada 5 (1 vida): punos 2 y 5, bolas 2 y 5, pincho 2
    };

    private int indicePatron = 0;
    private bool derrotaIniciada = false;
    private bool victoriaEnMarcha = false;
    private bool referenciasOk = false;

    private bool[] atacks;
    private Ataque[] ataques;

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

    //Spiderman
    private Vector3 posInicial_player;
    public GameObject player;

    //Campana
    private Vector2 posInicial_campana;
    public GameObject campana;

    //Venom
    private Vector2 posInicial_venom;
    private Vector2 posFinal_venom;
    private Vector2 posInicial_venom_defeat;
    private Vector2 posFinal_venom_defeat;
    private float velocidad_venom = 5f;

    public GameObject venom;
    public GameObject venom_defeat;

    //Ataques
    public GameObject inundacion;
    public GameObject cascada1;
    public GameObject cascada2;
    public GameObject cascada3;
    public GameObject puno1;
    public GameObject puno2;
    public GameObject puno3;
    public GameObject puno4;
    public GameObject puno5;
    public GameObject puno6;
    public GameObject puno7;
    public GameObject puno8;
    public GameObject bola1;
    public GameObject bola2;
    public GameObject bola3;
    public GameObject bola4;
    public GameObject bola5;
    public GameObject pincho1;
    public GameObject pincho2;

    //La dificultad crece segun las vidas que le quedan a Venom.
    private float Dificultad
    {
        get { return Mathf.Clamp01((6f - lifes) / 5f); }
    }

    private float FactorVelocidad
    {
        get { return Mathf.Lerp(1f, 1.6f, Dificultad); }
    }

    private float DuracionActiva
    {
        get { return Mathf.Lerp(3f, 2.2f, Dificultad); }
    }

    private float DuracionRetraida
    {
        get { return Mathf.Lerp(1f, 0.25f, Dificultad); }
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
        lifes = 6;
        startFight = false;
        startTareas = false;
        mv_venom = false;
        mv_venom_defeat = false;
        immortality = false;
        victoriaLista = false;
        introEnMarcha = false;
        bloqueoJugador = false;
    }

    //Devuelve la referencia del Inspector o, si falta, la busca por nombre avisando una sola vez.
    private GameObject ResolverReferencia(GameObject referencia, string nombre, string campo)
    {
        if (referencia != null)
        {
            return referencia;
        }

        GameObject encontrado = GameObject.Find(nombre);
        if (encontrado != null)
        {
            Debug.LogWarning("[VenomControler] La referencia '" + campo + "' no estaba asignada en el Inspector. Se encontro '" + nombre + "' por nombre.");
        }

        return encontrado;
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
        ComprobarReferencia(faltantes, cascada1, "cascada1");
        ComprobarReferencia(faltantes, cascada2, "cascada2");
        ComprobarReferencia(faltantes, cascada3, "cascada3");
        ComprobarReferencia(faltantes, puno1, "puno1");
        ComprobarReferencia(faltantes, puno2, "puno2");
        ComprobarReferencia(faltantes, puno3, "puno3");
        ComprobarReferencia(faltantes, puno4, "puno4");
        ComprobarReferencia(faltantes, puno5, "puno5");
        ComprobarReferencia(faltantes, puno6, "puno6");
        ComprobarReferencia(faltantes, puno7, "puno7");
        ComprobarReferencia(faltantes, puno8, "puno8");
        ComprobarReferencia(faltantes, bola1, "bola1");
        ComprobarReferencia(faltantes, bola2, "bola2");
        ComprobarReferencia(faltantes, bola3, "bola3");
        ComprobarReferencia(faltantes, bola4, "bola4");
        ComprobarReferencia(faltantes, bola5, "bola5");
        ComprobarReferencia(faltantes, pincho1, "pincho1");
        ComprobarReferencia(faltantes, pincho2, "pincho2");

        if (faltantes.Count == 0)
        {
            return true;
        }

        Debug.LogError("[VenomControler] Faltan referencias esenciales: " + string.Join(", ", faltantes) + ". El combate queda desactivado.");
        return false;
    }

    private static void ComprobarReferencia(List<string> faltantes, UnityEngine.Object referencia, string nombre)
    {
        if (referencia == null)
        {
            faltantes.Add(nombre);
        }
    }

    void Start()
    {
        //Referencias del Inspector; el nombre solo se usa como respaldo si falta alguna
        fundido = ResolverReferencia(fundido, "Panel", "fundido");
        animator = fundido != null ? fundido.GetComponent<Animator>() : null;

        player = ResolverReferencia(player, "player 1", "player");
        campana = ResolverReferencia(campana, "Campana_final", "campana");
        venom = ResolverReferencia(venom, "Venom_final", "venom");
        venom_defeat = ResolverReferencia(venom_defeat, "Venom_defeat_final", "venom_defeat");

        inundacion = ResolverReferencia(inundacion, "Ataque_inundacion_final", "inundacion");

        cascada1 = ResolverReferencia(cascada1, "Ataque_cascada_final", "cascada1");
        cascada2 = ResolverReferencia(cascada2, "Ataque_cascada_final (1)", "cascada2");
        cascada3 = ResolverReferencia(cascada3, "Ataque_cascada_final (2)", "cascada3");

        puno1 = ResolverReferencia(puno1, "Ataque_puno_final", "puno1");
        puno2 = ResolverReferencia(puno2, "Ataque_puno_final (1)", "puno2");
        puno3 = ResolverReferencia(puno3, "Ataque_puno_final (2)", "puno3");
        puno4 = ResolverReferencia(puno4, "Ataque_puno_final (3)", "puno4");
        puno5 = ResolverReferencia(puno5, "Ataque_puno_final (4)", "puno5");
        puno6 = ResolverReferencia(puno6, "Ataque_puno_final (5)", "puno6");
        puno7 = ResolverReferencia(puno7, "Ataque_puno_final (6)", "puno7");
        puno8 = ResolverReferencia(puno8, "Ataque_puno_final (7)", "puno8");

        bola1 = ResolverReferencia(bola1, "Ataque_bola_final", "bola1");
        bola2 = ResolverReferencia(bola2, "Ataque_bola_final (1)", "bola2");
        bola3 = ResolverReferencia(bola3, "Ataque_bola_final (2)", "bola3");
        bola4 = ResolverReferencia(bola4, "Ataque_bola_final (3)", "bola4");
        bola5 = ResolverReferencia(bola5, "Ataque_bola_final (4)", "bola5");

        pincho1 = ResolverReferencia(pincho1, "Ataque_pinchos_final", "pincho1");
        pincho2 = ResolverReferencia(pincho2, "Ataque_pinchos_final (1)", "pincho2");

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

        //El spawn real del jugador es el que se usa tambien al reiniciar.
        posInicial_player = player.transform.position;
        Player jugador = player.GetComponent<Player>();
        if (jugador != null)
        {
            jugador.EstablecerRespawn(posInicial_player);
        }

        posInicial_campana = new Vector2(8.5f, -0.5f);

        posInicial_venom = new Vector2(8.5f, -12);
        posFinal_venom = new Vector2(8.5f, -0.5f);
        posInicial_venom_defeat = new Vector2(22, -12);
        posFinal_venom_defeat = new Vector2(22, -1);

        //La lista mantiene el mismo orden que usaba el array de flags original.
        ataques = new Ataque[19];
        ataques[0] = new Ataque(inundacion, new Vector2(9.5f, -5.9f), new Vector2(9.5f, -2), 5f);

        ataques[1] = new Ataque(cascada1, new Vector2(-1, 35), new Vector2(-1, 7.5f), 25f);
        ataques[2] = new Ataque(cascada2, new Vector2(10, 35), new Vector2(10, 7.5f), 25f);
        ataques[3] = new Ataque(cascada3, new Vector2(21, 35), new Vector2(21, 7.5f), 25f);

        ataques[4] = new Ataque(puno1, new Vector2(-3.31f, -15), new Vector2(-3.31f, -1), 20f);
        ataques[5] = new Ataque(puno2, new Vector2(0.4400001f, -15), new Vector2(0.4400001f, -1), 20f);
        ataques[6] = new Ataque(puno3, new Vector2(4.19f, -15), new Vector2(4.19f, -1), 20f);
        ataques[7] = new Ataque(puno4, new Vector2(7.94f, -15), new Vector2(7.94f, -1), 20f);
        ataques[8] = new Ataque(puno5, new Vector2(11.75f, -15), new Vector2(11.75f, -1), 20f);
        ataques[9] = new Ataque(puno6, new Vector2(15.5f, -15), new Vector2(15.5f, -1), 20f);
        ataques[10] = new Ataque(puno7, new Vector2(19.25f, -15), new Vector2(19.25f, -1), 20f);
        ataques[11] = new Ataque(puno8, new Vector2(23f, -15), new Vector2(23f, -1), 20f);

        ataques[12] = new Ataque(bola1, new Vector2(41, 12), new Vector2(-22, 12), 25f);
        ataques[13] = new Ataque(bola2, new Vector2(41, 9), new Vector2(-22, 9), 25f);
        ataques[14] = new Ataque(bola3, new Vector2(41, 6), new Vector2(-22, 6), 25f);
        ataques[15] = new Ataque(bola4, new Vector2(41, 3), new Vector2(-22, 3), 25f);
        ataques[16] = new Ataque(bola5, new Vector2(41, 0), new Vector2(-22, 0), 25f);

        ataques[17] = new Ataque(pincho1, new Vector2(-17, 5), new Vector2(-8.7f, 5), 10f);
        ataques[18] = new Ataque(pincho2, new Vector2(36, 5), new Vector2(27.8f, 5), 10f);

        atacks = new bool[ataques.Length];
    }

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

        //Mientras Venom sube a su posicion no se ejecuta ningun ataque.
        if (introEnMarcha)
        {
            if (Vector2.Distance(venom.transform.position, posFinal_venom) <= 0.05f)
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

        bool primerToque = lifes == 6;

        lifes--;
        startFight = true;

        if (primerToque)
        {
            //El primer toque hace que Venom suba a su posicion.
            //Hasta que llegue no hay ataques y el jugador no puede moverse.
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

    //Activa la siguiente oleada siguiendo siempre el mismo patron.
    private void ActivarOleada()
    {
        int cantidad = Mathf.Clamp(6 - lifes, 1, 5);

        for (int i = 0; i < cantidad; i++)
        {
            int indice = patronAtaques[indicePatron % patronAtaques.Length];
            atacks[indice] = true;
            indicePatron++;
        }

        StartCoroutine(CicloOleada());
    }

    IEnumerator CicloOleada()
    {
        yield return new WaitForSecondsRealtime(DuracionActiva);
        TurnToOriginalPositions();

        yield return new WaitForSecondsRealtime(DuracionRetraida);

        if (!derrotaIniciada && startFight && lifes > 0)
        {
            startTareas = true;
        }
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
        TurnToOriginalPositions();
        ReposicionarAtaquesEnInicio();
    }

    public bool PuedeHacerDano()
    {
        return startFight && !immortality && venom != null &&
               Vector2.Distance(venom.transform.position, posFinal_venom) <= 0.1f;
    }

    //La victoria se habilita cuando pasa el tiempo de espera tras la derrota.
    public static bool PuedeGanar()
    {
        return victoriaLista;
    }

    public void ReiniciarPelea()
    {
        if (!referenciasOk || !PuedeHacerDano())
        {
            return;
        }

        ReiniciarPeleaPorMuerte();
    }

    //El respawn del jugador reinicia la pelea completa: vidas, campana, Venom y ataques vuelven al inicio.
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
        ResetProgress();
        indicePatron = 0;
        derrotaIniciada = false;
        victoriaEnMarcha = false;

        TurnToOriginalPositions();

        player.transform.position = posInicial_player;
        Player jugador = player.GetComponent<Player>();
        if (jugador != null)
        {
            jugador.ReiniciarEstado();
        }

        venom.transform.position = posInicial_venom;
        venom_defeat.transform.position = posInicial_venom_defeat;
        ReposicionarAtaquesEnInicio();

        if (campana != null)
        {
            campana.transform.position = posInicial_campana;
        }

        CampanaControler.RestartPosition();
    }

    private void TurnToOriginalPositions()
    {
        for (int i = 0; i < atacks.Length; i++)
        {
            atacks[i] = false;
        }
    }

    private void ReposicionarAtaquesEnInicio()
    {
        for (int i = 0; i < ataques.Length; i++)
        {
            ataques[i].objeto.transform.position = ataques[i].inicio;
        }
    }

    private void MoverAtaques()
    {
        for (int i = 0; i < ataques.Length; i++)
        {
            Ataque ataque = ataques[i];
            Vector2 destino = atacks[i] ? ataque.fin : ataque.inicio;
            ataque.objeto.transform.position = Vector2.MoveTowards(
                ataque.objeto.transform.position,
                destino,
                ataque.velocidad * FactorVelocidad * Time.deltaTime);
        }
    }

    private void MoveVenom()
    {
        if (mv_venom)
        {
            venom.transform.position = Vector2.MoveTowards(venom.transform.position, posFinal_venom, velocidad_venom * Time.deltaTime);
        }
        else
        {
            venom.transform.position = Vector2.MoveTowards(venom.transform.position, posInicial_venom, velocidad_venom * Time.deltaTime);
        }
    }

    private void DefeatVenom()
    {
        venom_defeat.transform.position = Vector2.MoveTowards(venom_defeat.transform.position, posFinal_venom_defeat, velocidad_venom * Time.deltaTime);

        if (!victoriaEnMarcha && Vector2.Distance(venom_defeat.transform.position, posFinal_venom_defeat) <= 0.02f)
        {
            victoriaEnMarcha = true;
            StartCoroutine(VictoriaEnCincoSegundos());
        }
    }

    IEnumerator VictoriaEnCincoSegundos()
    {
        yield return new WaitForSecondsRealtime(5f);

        if (!victoriaLista)
        {
            victoriaLista = true;
            Botones.CargarEscena(Botones.FinalSceneName);
        }
    }
}
