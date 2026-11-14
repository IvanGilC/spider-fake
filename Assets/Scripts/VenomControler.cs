using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class VenomControler : MonoBehaviour
{
    [HideInInspector] public Animator animator;
    public GameObject fundido;

    private static float lifes = 6;
    private static bool startFight = false;
    private static bool startTareas = false;
    public static bool immortality = false;

    private int rd1;
    private int rd2;
    private int rd3;
    private int rd4;
    private int rd5;

    private bool[] atacks;
    private bool referenciasOk;

    //Spiderman
    private Vector2 posInicial_player;
    public GameObject player;

    //Campana
    private Vector2 posInicial_campana;
    public GameObject campana;

    //Venom
    private Vector2 posInicial_venom;
    private Vector2 posFinal_venom;
    private Vector2 posInicial_venom_defeat;
    private Vector2 posFinal_venom_defeat;

    private float velocidad_venom = 0.5f * 10;

    public GameObject venom;
    public GameObject venom_defeat;

    private static bool mv_venom = false;
    private static bool mv_venom_defeat = false;

    //Inundacion
    private Vector2 posInicial_inundacion;
    private Vector2 posFinal_inundacion;
    private float velocidad_inundacion = 0.5f * 10;
    public GameObject inundacion;
    private bool at_inundacion = false;
    bool a;

    //Casacadas
    private Vector2 posInicial_cascada1;
    private Vector2 posFinal_cascada1;
    private Vector2 posInicial_cascada2;
    private Vector2 posFinal_cascada2;
    private Vector2 posInicial_cascada3;
    private Vector2 posFinal_cascada3;

    private bool at_cascada1 = false;
    private bool at_cascada2 = false;
    private bool at_cascada3 = false;

    private float velocidad_cascadas = 2.5f * 10;

    public GameObject cascada1;
    public GameObject cascada2;
    public GameObject cascada3;

    //Punos
    private Vector2 posInicial_puno1;
    private Vector2 posFinal_puno1;
    private Vector2 posInicial_puno2;
    private Vector2 posFinal_puno2;
    private Vector2 posInicial_puno3;
    private Vector2 posFinal_puno3;
    private Vector2 posInicial_puno4;
    private Vector2 posFinal_puno4;
    private Vector2 posInicial_puno5;
    private Vector2 posFinal_puno5;
    private Vector2 posInicial_puno6;
    private Vector2 posFinal_puno6;
    private Vector2 posInicial_puno7;
    private Vector2 posFinal_puno7;
    private Vector2 posInicial_puno8;
    private Vector2 posFinal_puno8;

    private bool at_puno1 = false;
    private bool at_puno2 = false;
    private bool at_puno3 = false;
    private bool at_puno4 = false;
    private bool at_puno5 = false;
    private bool at_puno6 = false;
    private bool at_puno7 = false;
    private bool at_puno8 = false;

    private float velocidad_punos = 2 * 10;

    public GameObject puno1;
    public GameObject puno2;
    public GameObject puno3;
    public GameObject puno4;
    public GameObject puno5;
    public GameObject puno6;
    public GameObject puno7;
    public GameObject puno8;

    //Bolas
    private Vector2 posInicial_bola1;
    private Vector2 posFinal_bola1;
    private Vector2 posInicial_bola2;
    private Vector2 posFinal_bola2;
    private Vector2 posInicial_bola3;
    private Vector2 posFinal_bola3;
    private Vector2 posInicial_bola4;
    private Vector2 posFinal_bola4;
    private Vector2 posInicial_bola5;
    private Vector2 posFinal_bola5;

    private bool at_bola1 = false;
    private bool at_bola2 = false;
    private bool at_bola3 = false;
    private bool at_bola4 = false;
    private bool at_bola5 = false;

    private float velocidad_bolas = 2.5f * 10;

    public GameObject bola1;
    public GameObject bola2;
    public GameObject bola3;
    public GameObject bola4;
    public GameObject bola5;

    //Pinchos
    private Vector2 posInicial_pincho1;
    private Vector2 posFinal_pincho1;
    private Vector2 posInicial_pincho2;
    private Vector2 posFinal_pincho2;

    private bool at_pincho1 = false;
    private bool at_pincho2 = false;

    private float velocidad_pinchos = 1 * 10;

    public GameObject pincho1;
    public GameObject pincho2;

    private void Awake()
    {
        ResetProgress();
    }

    private static void ResetProgress()
    {
        lifes = 6;
        startFight = false;
        startTareas = false;
        mv_venom = false;
        mv_venom_defeat = false;
        immortality = false;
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

        atacks = new bool[19] {
            at_inundacion,
            at_cascada1,
            at_cascada2,
            at_cascada3,
            at_puno1,
            at_puno2,
            at_puno3,
            at_puno4,
            at_puno5,
            at_puno6,
            at_puno7,
            at_puno8,
            at_bola1,
            at_bola2,
            at_bola3,
            at_bola4,
            at_bola5,
            at_pincho1,
            at_pincho2
        };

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


        posInicial_player = new Vector2(5.4f, 14);

        posInicial_campana = new Vector2(8.5f, -0.5f);

        posInicial_venom = new Vector2(8.5f, -12);
        posFinal_venom = new Vector2(8.5f, -0.5f);
        posInicial_venom_defeat = new Vector2(22, -12);
        posFinal_venom_defeat = new Vector2(22, -1);

        posInicial_inundacion = new Vector2(9.5f, -5.9f);
        posFinal_inundacion = new Vector2(9.5f, -2);

        posInicial_cascada1 = new Vector2(-1, 35);
        posInicial_cascada2 = new Vector2(10, 35);
        posInicial_cascada3 = new Vector2(21, 35);
        posFinal_cascada1 = new Vector2(-1, 7.5f);
        posFinal_cascada2 = new Vector2(10, 7.5f);
        posFinal_cascada3 = new Vector2(21, 7.5f);

        posInicial_puno1 = new Vector2(-3.31f, -15);
        posInicial_puno2 = new Vector2(0.4400001f, -15);
        posInicial_puno3 = new Vector2(4.19f, -15);
        posInicial_puno4 = new Vector2(7.94f, -15);
        posInicial_puno5 = new Vector2(11.75f, -15);
        posInicial_puno6 = new Vector2(15.5f, -15);
        posInicial_puno7 = new Vector2(19.25f, -15);
        posInicial_puno8 = new Vector2(23f, -15);
        posFinal_puno1 = new Vector2(-3.31f, -1);
        posFinal_puno2 = new Vector2(0.4400001f, -1);
        posFinal_puno3 = new Vector2(4.19f, -1);
        posFinal_puno4 = new Vector2(7.94f, -1);
        posFinal_puno5 = new Vector2(11.75f, -1);
        posFinal_puno6 = new Vector2(15.5f, -1);
        posFinal_puno7 = new Vector2(19.25f, -1);
        posFinal_puno8 = new Vector2(23f, -1);

        posInicial_bola1 = new Vector2(41, 12);
        posInicial_bola2 = new Vector2(41, 9);
        posInicial_bola3 = new Vector2(41, 6);
        posInicial_bola4 = new Vector2(41, 3);
        posInicial_bola5 = new Vector2(41, 0);

        posFinal_bola1 = new Vector2(-22, 12);
        posFinal_bola2 = new Vector2(-22, 9);
        posFinal_bola3 = new Vector2(-22, 6);
        posFinal_bola4 = new Vector2(-22, 3);
        posFinal_bola5 = new Vector2(-22, 0);

        posInicial_pincho1 = new Vector2(-17, 5);
        posInicial_pincho2 = new Vector2(36, 5);

        posFinal_pincho1 = new Vector2(-8.7f, 5);
        posFinal_pincho2 = new Vector2(27.8f, 5);
    }

    void Update()
    {
        if (!referenciasOk)
        {
            return;
        }

        if (startFight)
        {

            //if (Input.GetKeyDown(KeyCode.E)) { lifes = 5; }
            //if (Input.GetKeyDown(KeyCode.R)) { lifes = 4; }
            //if (Input.GetKeyDown(KeyCode.T)) { lifes = 3; }
            //if (Input.GetKeyDown(KeyCode.Y)) { lifes = 2; }
            //if (Input.GetKeyDown(KeyCode.U)) { lifes = 1; }
            //if (Input.GetKeyDown(KeyCode.I)) { lifes = 0; }

            if (mv_venom_defeat) { DefeatVenom(); }

            if (startTareas)
            {
                startTareas = false;

                rd1 = UnityEngine.Random.Range(0, 19);
                rd2 = UnityEngine.Random.Range(0, 19);
                rd3 = UnityEngine.Random.Range(0, 19);
                rd4 = UnityEngine.Random.Range(0, 19);
                rd5 = UnityEngine.Random.Range(0, 19);

                if (lifes == 5)
                {
                    if (!mv_venom) { mv_venom = true; }
                    atacks[rd1] = true;
                    StartCoroutine(ResetAtacks());
                }
                else if (lifes == 4)
                {
                    atacks[rd1] = true;
                    atacks[rd2] = true;
                    StartCoroutine(ResetAtacks());
                }
                else if (lifes == 3)
                {
                    atacks[rd1] = true;
                    atacks[rd2] = true;
                    atacks[rd3] = true;
                    StartCoroutine(ResetAtacks());
                }
                else if (lifes == 2)
                {
                    atacks[rd1] = true;
                    atacks[rd2] = true;
                    atacks[rd3] = true;
                    atacks[rd4] = true;
                    StartCoroutine(ResetAtacks());
                }
                else if (lifes == 1)
                {
                    atacks[rd1] = true;
                    atacks[rd2] = true;
                    atacks[rd3] = true;
                    atacks[rd4] = true;
                    atacks[rd5] = true;
                    StartCoroutine(ResetAtacks());
                }
                else if (lifes <= 0)
                {
                    mv_venom = false;
                    StartCoroutine(Venom_Defeat());
                }
                
            }

            MoveVenom();
            AtackInundacion();
            AtackCascada1();
            AtackCascada2();
            AtackCascada3();
            AtackPuno1();
            AtackPuno2();
            AtackPuno3();
            AtackPuno4();
            AtackPuno5();
            AtackPuno6();
            AtackPuno7();
            AtackPuno8();
            AtackBola1();
            AtackBola2();
            AtackBola3();
            AtackBola4();
            AtackBola5();
            AtackPincho1();
            AtackPincho2();
        }
    }

    public static void venomRestarVidas()
    {
        if (lifes == 6) { startTareas = true; }

        lifes--;
        startFight = true;

        if (lifes == 0)
        {
            mv_venom_defeat = true;
            immortality = true;
            startTareas = true;
        }
    }

    IEnumerator ResetAtacks()
    {
        yield return new WaitForSecondsRealtime(3);
        TurnToOriginalPositions();

        yield return new WaitForSecondsRealtime(1);
        startTareas = true;
    }

    IEnumerator Venom_Defeat()
    {
        yield return new WaitForSecondsRealtime(3);
        mv_venom_defeat = true;
    }

    public bool PuedeHacerDano()
    {
        return startFight && !immortality && venom != null &&
               Vector2.Distance(venom.transform.position, posFinal_venom) <= 0.1f;
    }

    //La victoria solo es valida cuando la secuencia de derrota ya comenzo.
    public static bool PuedeGanar()
    {
        return mv_venom_defeat;
    }

    public void ReiniciarPelea()
    {
        if (!referenciasOk || !PuedeHacerDano())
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

        ResetProgress();

        atacks[0] = false;
        atacks[1] = false;
        atacks[2] = false;
        atacks[3] = false;
        atacks[4] = false;
        atacks[5] = false;
        atacks[6] = false;
        atacks[7] = false;
        atacks[8] = false;
        atacks[9] = false;
        atacks[10] = false;
        atacks[11] = false;
        atacks[12] = false;
        atacks[13] = false;
        atacks[14] = false;
        atacks[15] = false;
        atacks[16] = false;
        atacks[17] = false;
        atacks[18] = false;

        player.transform.position = posInicial_player;
        Player jugador = player.GetComponent<Player>();
        if (jugador != null)
        {
            jugador.ReiniciarEstado();
        }

        venom.transform.position = posInicial_venom;
        venom_defeat.transform.position = posInicial_venom_defeat;
        inundacion.transform.position = posInicial_inundacion;
        cascada1.transform.position = posInicial_cascada1;
        cascada2.transform.position = posInicial_cascada2;
        cascada3.transform.position = posInicial_cascada3;
        puno1.transform.position = posInicial_puno1;
        puno2.transform.position = posInicial_puno2;
        puno3.transform.position = posInicial_puno3;
        puno4.transform.position = posInicial_puno4;
        puno5.transform.position = posInicial_puno5;
        puno6.transform.position = posInicial_puno6;
        puno7.transform.position = posInicial_puno7;
        puno8.transform.position = posInicial_puno8;
        bola1.transform.position = posInicial_bola1;
        bola2.transform.position = posInicial_bola2;
        bola3.transform.position = posInicial_bola3;
        bola4.transform.position = posInicial_bola4;
        bola5.transform.position = posInicial_bola5;
        pincho1.transform.position = posInicial_pincho1;
        pincho2.transform.position = posInicial_pincho2;
        if (campana != null)
        {
            campana.transform.position = posInicial_campana;
        }

        CampanaControler.RestartPosition();
    }

    private void TurnToOriginalPositions()
    {
        atacks[0] = false;
        atacks[1] = false;
        atacks[2] = false;
        atacks[3] = false;
        atacks[4] = false;
        atacks[5] = false;
        atacks[6] = false;
        atacks[7] = false;
        atacks[8] = false;
        atacks[9] = false;
        atacks[10] = false;
        atacks[11] = false;
        atacks[12] = false;
        atacks[13] = false;
        atacks[14] = false;
        atacks[15] = false;
        atacks[16] = false;
        atacks[17] = false;
        atacks[18] = false;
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
    }

    private void AtackInundacion()
    {
        if (atacks[0])
        {
            inundacion.transform.position = Vector2.MoveTowards(inundacion.transform.position, posFinal_inundacion, velocidad_inundacion * Time.deltaTime);
        }
        else
        {
            inundacion.transform.position = Vector2.MoveTowards(inundacion.transform.position, posInicial_inundacion, velocidad_inundacion * Time.deltaTime);
        }
    }
    private void AtackCascada1()
    {

        if (atacks[1])
        {
            cascada1.transform.position = Vector2.MoveTowards(cascada1.transform.position, posFinal_cascada1, velocidad_cascadas * Time.deltaTime);
        }
        else
        {
            cascada1.transform.position = Vector2.MoveTowards(cascada1.transform.position, posInicial_cascada1, velocidad_cascadas * Time.deltaTime);
        }
    }
    private void AtackCascada2()
    {

        if (atacks[2])
        {
            cascada2.transform.position = Vector2.MoveTowards(cascada2.transform.position, posFinal_cascada2, velocidad_cascadas * Time.deltaTime);
        }
        else
        {
            cascada2.transform.position = Vector2.MoveTowards(cascada2.transform.position, posInicial_cascada2, velocidad_cascadas * Time.deltaTime);
        }
    }
    private void AtackCascada3()
    {

        if (atacks[3])
        {
            cascada3.transform.position = Vector2.MoveTowards(cascada3.transform.position, posFinal_cascada3, velocidad_cascadas * Time.deltaTime);
        }
        else
        {
            cascada3.transform.position = Vector2.MoveTowards(cascada3.transform.position, posInicial_cascada3, velocidad_cascadas * Time.deltaTime);
        }
    }
    private void AtackPuno1()
    {

        if (atacks[4])
        {
            puno1.transform.position = Vector2.MoveTowards(puno1.transform.position, posFinal_puno1, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno1.transform.position = Vector2.MoveTowards(puno1.transform.position, posInicial_puno1, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno2()
    {

        if (atacks[5])
        {
            puno2.transform.position = Vector2.MoveTowards(puno2.transform.position, posFinal_puno2, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno2.transform.position = Vector2.MoveTowards(puno2.transform.position, posInicial_puno2, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno3()
    {

        if (atacks[6])
        {
            puno3.transform.position = Vector2.MoveTowards(puno3.transform.position, posFinal_puno3, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno3.transform.position = Vector2.MoveTowards(puno3.transform.position, posInicial_puno3, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno4()
    {

        if (atacks[7])
        {
            puno4.transform.position = Vector2.MoveTowards(puno4.transform.position, posFinal_puno4, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno4.transform.position = Vector2.MoveTowards(puno4.transform.position, posInicial_puno4, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno5()
    {

        if (atacks[8])
        {
            puno5.transform.position = Vector2.MoveTowards(puno5.transform.position, posFinal_puno5, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno5.transform.position = Vector2.MoveTowards(puno5.transform.position, posInicial_puno5, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno6()
    {

        if (atacks[9])
        {
            puno6.transform.position = Vector2.MoveTowards(puno6.transform.position, posFinal_puno6, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno6.transform.position = Vector2.MoveTowards(puno6.transform.position, posInicial_puno6, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno7()
    {

        if (atacks[10])
        {
            puno7.transform.position = Vector2.MoveTowards(puno7.transform.position, posFinal_puno7, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno7.transform.position = Vector2.MoveTowards(puno7.transform.position, posInicial_puno7, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackPuno8()
    {

        if (atacks[11])
        {
            puno8.transform.position = Vector2.MoveTowards(puno8.transform.position, posFinal_puno8, velocidad_punos * Time.deltaTime);
        }
        else
        {
            puno8.transform.position = Vector2.MoveTowards(puno8.transform.position, posInicial_puno8, velocidad_punos * Time.deltaTime);
        }
    }
    private void AtackBola1()
    {

        if (atacks[12])
        {
            bola1.transform.position = Vector2.MoveTowards(bola1.transform.position, posFinal_bola1, velocidad_bolas * Time.deltaTime);
        }
        else
        {
            bola1.transform.position = Vector2.MoveTowards(bola1.transform.position, posInicial_bola1, velocidad_bolas * Time.deltaTime);
        }
    }
    private void AtackBola2()
    {

        if (atacks[13])
        {
            bola2.transform.position = Vector2.MoveTowards(bola2.transform.position, posFinal_bola2, velocidad_bolas * Time.deltaTime);
        }
        else
        {
            bola2.transform.position = Vector2.MoveTowards(bola2.transform.position, posInicial_bola2, velocidad_bolas * Time.deltaTime);
        }
    }
    private void AtackBola3()
    {

        if (atacks[14])
        {
            bola3.transform.position = Vector2.MoveTowards(bola3.transform.position, posFinal_bola3, velocidad_bolas * Time.deltaTime);
        }
        else
        {
            bola3.transform.position = Vector2.MoveTowards(bola3.transform.position, posInicial_bola3, velocidad_bolas * Time.deltaTime);
        }
    }
    private void AtackBola4()
    {

        if (atacks[15])
        {
            bola4.transform.position = Vector2.MoveTowards(bola4.transform.position, posFinal_bola4, velocidad_bolas * Time.deltaTime);
        }
        else
        {
            bola4.transform.position = Vector2.MoveTowards(bola4.transform.position, posInicial_bola4, velocidad_bolas * Time.deltaTime);
        }
    }
    private void AtackBola5()
    {

        if (atacks[16])
        {
            bola5.transform.position = Vector2.MoveTowards(bola5.transform.position, posFinal_bola5, velocidad_bolas * Time.deltaTime);
        }
        else
        {
            bola5.transform.position = Vector2.MoveTowards(bola5.transform.position, posInicial_bola5, velocidad_bolas * Time.deltaTime);
        }
    }
    private void AtackPincho1()
    {

        if (atacks[17])
        {
            pincho1.transform.position = Vector2.MoveTowards(pincho1.transform.position, posFinal_pincho1, velocidad_pinchos * Time.deltaTime);
        }
        else
        {
            pincho1.transform.position = Vector2.MoveTowards(pincho1.transform.position, posInicial_pincho1, velocidad_pinchos * Time.deltaTime);
        }
    }
    private void AtackPincho2()
    {

        if (atacks[18])
        {
            pincho2.transform.position = Vector2.MoveTowards(pincho2.transform.position, posFinal_pincho2, velocidad_pinchos * Time.deltaTime);
        }
        else
        {
            pincho2.transform.position = Vector2.MoveTowards(pincho2.transform.position, posInicial_pincho2, velocidad_pinchos * Time.deltaTime);
        }
    }
}