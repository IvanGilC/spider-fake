
using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public enum States { Idle, Walk, Jump, Climb, Swing, Climb_Not_Moving };
    public States mState;
    Rigidbody2D rb;
    public Vector2 speed;
    public float moveX, moveY;
    public float gravedadInicial;
    public float maxSpeed;
    Vector2 velocidad = Vector2.zero;
    GameController gameController;
    public GameController gameController2;
    VenomControler venomControler;
    float nextDeathTime;

    //Audios
    AudioSource correr, viento;
    public AudioClip correrAudio, vientoAudio;

    //Variables para balanceo
    private LineRenderer lineRend;
    private SpringJoint2D springJoint;
    public GameObject nodo;
    public Vector2 speedSwing;
    public Transform firePoint;
    SpriteRenderer spriteRenderer;
    Vector2 nodoAnclajeLocal = Vector2.zero;

    //Variables para mirada
    bool ready, wait;
    String motivo;
    float startTime, pressTime, countdown;

    Animator s_animator;

    //Escalar
    BoxCollider2D boxColl;
    public Vector2 speedClimb;

    //Respawn y Checkpoints
    Vector3 respawnPoint;
    bool movimientoCongelado;

    /*//Variables de salto
    [Header("Salto")]
    [SerializeField] private float fuerzaDeSalto;
    [SerializeField] private LayerMask queEsSuelo;
    [SerializeField] private Transform controladorSuelo;
    [SerializeField] private Vector3 dimensionesCaja;
    [SerializeField] private bool enSuelo;*/

    // Start is called before the first frame update
    void Start()
    {


        gameController = FindObjectOfType(typeof(GameController)) as GameController;
        venomControler = FindObjectOfType<VenomControler>();
        mState = States.Idle;
        rb = GetComponent<Rigidbody2D>();
        boxColl = GetComponentInChildren<BoxCollider2D>();
        rb.gravityScale = gravedadInicial;
        s_animator = GetComponent<Animator>();

        //Balanceo
        lineRend = GetComponent<LineRenderer>();
        springJoint = GetComponent<SpringJoint2D>();

        lineRend.enabled = false;
        springJoint.enabled = false;
        nodo = null;

        //mirada
        countdown = 2.0f;
        ready = false;
        wait = false;

        //Respawn
        respawnPoint = transform.position;

        //Audio
        crearCorrer();
    }

    // Update is called once per frame
    void Update()
    {

        //Durante la entrada del jefe el jugador no se mueve, pero su animacion sigue.
        if (venomControler != null && venomControler.JugadorBloqueado)
        {
            CongelarMovimiento();
            return;
        }

        if (movimientoCongelado)
        {
            movimientoCongelado = false;
            rb.gravityScale = gravedadInicial;
        }

        /*//Dibujar rayo hacia abajo etc
        Debug.DrawRay(transform.position, Vector3.down *20, Color.red);
        RaycastHit hit; //???
        if(Physics.Raycast(transform.position, Vector3.down *20, out hit))
        {
            if(hit.transform.tag == "etiqueta suelo") //para ver si te chocas con el suelo
            {
                Debug.Log("Suelo");
            }
        }*/

        //Debug.Log(boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")));
        switch (mState)
        {
            case States.Idle:
                if (boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")) && Input.GetKeyDown("x"))
                {
                    mState = States.Climb;
                }
                else if (rb.linearVelocity.y != 0.0f && !boxColl.IsTouchingLayers(LayerMask.GetMask("Coche")))
                {
                    mState = States.Jump;
                }
                else if ((rb.linearVelocity.y == 0.0f && rb.linearVelocity.x != 0.0f) || (boxColl.IsTouchingLayers(LayerMask.GetMask("Coche")) && rb.linearVelocity.x != 0.0f))
                {
                    mState = States.Walk;
                }
                break;

            case States.Walk:
                if (correr != null)
                {
                    correr.Pause();
                }

                if (boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")) && Input.GetKeyDown("x"))
                {
                    mState = States.Climb;
                }
                else if (rb.linearVelocity.y != 0.0f && !boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")) && !boxColl.IsTouchingLayers(LayerMask.GetMask("Coche")))
                {
                    mState = States.Jump;
                }
                else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x == 0.0f)
                {
                    mState = States.Idle;
                }
                else
                {
                    if (correr != null)
                    {
                        correr.UnPause();
                    }
                }
                break;

            case States.Jump:
                if (gameController != null)
                {
                    gameController.restartShake();
                }

                if (boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")) && Input.GetKeyDown("x"))
                {
                    mState = States.Climb;
                }
                else if (nodo != null && Input.GetKeyDown("c"))
                {
                    mState = States.Swing;
                }
                else if ((rb.linearVelocity.y == 0.0f && rb.linearVelocity.x == 0.0f) || (boxColl.IsTouchingLayers(LayerMask.GetMask("Coche")) && rb.linearVelocity.x == 0.0f))
                {
                    mState = States.Idle;
                }
                else if ((rb.linearVelocity.y == 0.0f && rb.linearVelocity.x != 0.0f && !boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable"))) || (boxColl.IsTouchingLayers(LayerMask.GetMask("Coche")) && rb.linearVelocity.x != 0.0f))
                {
                    mState = States.Walk;
                }
                break;

            case States.Climb:
                if (rb.linearVelocity.y == 0.0f)
                {
                    mState = States.Climb_Not_Moving;
                }
                if (!Input.GetKey("x") || !boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")))
                {
                    rb.gravityScale = gravedadInicial;
                    if (rb.linearVelocity.y != 0.0f)
                    {
                        mState = States.Jump;
                    }
                    else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x == 0.0f)
                    {
                        mState = States.Idle;
                    }
                    else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x != 0.0f)
                    {
                        mState = States.Walk;
                    }
                }
                break;

            case States.Climb_Not_Moving:
                if (rb.linearVelocity.y != 0.0f)
                {
                    mState = States.Climb;
                }
                if (!Input.GetKey("x") || !boxColl.IsTouchingLayers(LayerMask.GetMask("Escalable")))
                {
                    rb.gravityScale = gravedadInicial;
                    if (rb.linearVelocity.y != 0.0f)
                    {
                        mState = States.Jump;
                    }
                    else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x == 0.0f)
                    {
                        mState = States.Idle;
                    }
                    else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x != 0.0f)
                    {
                        mState = States.Walk;
                    }
                }
                break;

            case States.Swing:
                if (!Input.GetKey("c"))
                {
                    if (gameController != null)
                    {
                        gameController.restartVision();
                    }

                    lineRend.enabled = false;
                    springJoint.enabled = false;
                    springJoint.connectedBody = null;
                    quitarNodo();

                    if (rb.linearVelocity.y != 0.0f)
                    {
                        mState = States.Jump;
                    }
                    else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x == 0.0f)
                    {
                        mState = States.Idle;
                    }
                    else if (rb.linearVelocity.y == 0.0f && rb.linearVelocity.x != 0.0f)
                    {
                        mState = States.Walk;
                    }
                }
                break;

        }

        switch (mState)
        {
            case States.Idle:
                //animacion de Idle
                s_animator.SetInteger("State", 0);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0.0f;
                
                if (Input.GetKeyDown("space"))
                {
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                }

                rb.linearVelocity = new Vector2(speed.x * moveX * Time.fixedDeltaTime, rb.linearVelocity.y);

                //Mirar hacia abajo o hacia arriba
                if ((Input.GetKeyDown("down") && !ready))
                {
                    startTime = Time.time;
                    pressTime = startTime + countdown;
                    ready = true;
                    motivo = "down";
                }

                if ((Input.GetKeyDown("up") && !ready))
                {
                    startTime = Time.time;
                    pressTime = startTime + countdown;
                    ready = true;
                    motivo = "up";
                }

                if ((Input.GetKeyUp("down") || Input.GetKeyUp("up"))){
                    ready = false;
                    wait = false;
                    if (gameController != null)
                    {
                        gameController.restartOffset();
                    }
                }

                if(Time.time >= pressTime && ready && !wait)
                {
                    if (gameController != null)
                    {
                        gameController.changeLookCamera(motivo, wait);
                    }

                    wait = true;
                }
                break;

            case States.Walk:

                if (correr != null)
                {
                    correr.UnPause();
                }
                //animacion de Walk
                s_animator.SetInteger("State", 1);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0.0f;
                
                if (moveX < 0.0f)
                {
                    transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else if(moveX > 0.0f)
                {
                    transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                
                if (Input.GetKeyDown("space"))
                {
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                }

                rb.linearVelocity = new Vector2(speed.x * moveX * Time.fixedDeltaTime, rb.linearVelocity.y);
                break;

            case States.Jump:
                //animacion de jump
                s_animator.SetInteger("State", 2);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0f;
                if (moveX < 0.0f)
                {
                    transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else if (moveX > 0.0f)
                {
                    transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                if (gameController != null)
                {
                    if(rb.linearVelocity.y < -15)
                    {
                        gameController.caidaCamera();
                    }
                    else
                    {
                        gameController.restartShake();
                    }
                }
                rb.linearVelocity = new Vector2(speed.x * moveX * Time.fixedDeltaTime, rb.linearVelocity.y);
                break;

            case States.Climb:

                s_animator.SetInteger("State", 3);
                
                moveY = Input.GetAxisRaw("Vertical");
                moveX = Input.GetAxisRaw("Horizontal");
                rb.gravityScale = 0;
                
                if (Input.GetKeyDown("space") && moveY == 0)
                {
                    rb.gravityScale = gravedadInicial;
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                    mState = States.Jump;
                }
                    
                rb.linearVelocity = new Vector2(0f, speedClimb.y * moveY * Time.fixedDeltaTime);
                break;

            case States.Climb_Not_Moving:
                s_animator.SetInteger("State", 4);

                moveY = Input.GetAxisRaw("Vertical");
                moveX = Input.GetAxisRaw("Horizontal");
                rb.gravityScale = 0;
                if (Input.GetKeyDown("space"))
                {
                    rb.gravityScale = gravedadInicial;
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                    mState = States.Jump;
                }

                rb.linearVelocity = new Vector2(0f, speedClimb.y * moveY * Time.fixedDeltaTime);
                break;

            case States.Swing:
                if (nodo == null)
                {
                    lineRend.enabled = false;
                    springJoint.enabled = false;
                    springJoint.connectedBody = null;
                    mState = States.Jump;
                    break;
                }

                s_animator.SetInteger("State", 5);
                lineRend.enabled = true;
                springJoint.enabled = true;

                springJoint.connectedBody = nodo.GetComponent<Rigidbody2D>();
                springJoint.connectedAnchor = nodoAnclajeLocal;
                lineRend.SetPosition(0, firePoint.position);
                lineRend.SetPosition(1, nodo.transform.TransformPoint(nodoAnclajeLocal));

                if (gameController != null)
                {
                    gameController.balanceoCamera();
                }

                moveX = Input.GetAxisRaw("Horizontal");
                if(moveX != 0) {
                    rb.AddForce(new Vector2(speedSwing.x * moveX * Time.fixedDeltaTime, 0f));
                }

                if (Input.GetKeyDown("space"))
                {
                    lineRend.enabled = false;
                    springJoint.enabled = false;
                    springJoint.connectedBody = null;
                    quitarNodo();
                    if (gameController != null)
                    {
                        gameController.restartVision();
                    }

                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                    mState = States.Jump;
                }


                break;
        }
    }

    //Inmoviliza al jugador sin parar el Animator: la animacion de idle sigue reproduciendose.
    private void CongelarMovimiento()
    {
        if (!movimientoCongelado)
        {
            movimientoCongelado = true;
            ReiniciarEstado();
            rb.gravityScale = 0f;
            s_animator.SetInteger("State", 0);
        }

        moveX = 0f;
        moveY = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        /*Debug.Log(collision.gameObject.transform.localEulerAngles.z);

        gameObject.transform.localEulerAngles = collision.gameObject.transform.localEulerAngles * -1;*/

        bool tocaCoche = boxColl.IsTouchingLayers(LayerMask.GetMask("Coche"));
        bool tocaMuerte = collision.gameObject.tag == "Muerte" || boxColl.IsTouchingLayers(LayerMask.GetMask("Muerte"));

        if (tocaMuerte && !tocaCoche)
        {
            muerteJugador();
        }

        if (collision.gameObject.tag == "PuretaBoss")
        {
            Botones.CargarEscena(Botones.FinalBossSceneName);
        }

        if (collision.gameObject.tag == "Victoria" && VenomControler.PuedeGanar())
        {
            Botones.CargarEscena(Botones.FinalSceneName);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Victoria" && VenomControler.PuedeGanar())
        {
            Botones.CargarEscena(Botones.FinalSceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ComprobarTriggerMuerte(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        ComprobarTriggerMuerte(collision);
    }

    //Los ataques del jefe son triggers de la capa Muerte: cualquier contacto mata.
    public void ComprobarTriggerMuerte(Collider2D collision)
    {
        if (collision == null)
        {
            return;
        }

        if (venomControler != null && VenomControler.immortality)
        {
            return;
        }

        bool esMuerte = collision.gameObject.layer == LayerMask.NameToLayer("Muerte") ||
                        collision.CompareTag("Muerte") ||
                        collision.transform.root.CompareTag("Muerte");

        if (!esMuerte || boxColl.IsTouchingLayers(LayerMask.GetMask("Coche")))
        {
            return;
        }

        //El trigger de los brazos tiene un radio grande para poder engancharse a los ganchos.
        //No cuenta como contacto: solo se muere si el ataque toca el cuerpo real del jugador.
        if (!TocaCuerpo(collision))
        {
            return;
        }

        muerteJugador();
    }

    private bool TocaCuerpo(Collider2D otro)
    {
        if (boxColl == null || otro == null)
        {
            return true;
        }

        ColliderDistance2D distancia = otro.Distance(boxColl);
        if (!distancia.isValid)
        {
            return true;
        }

        return distancia.isOverlapped || distancia.distance <= 0.05f;
    }

    /*private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.transform.localEulerAngles.z != 0)
        {
            Debug.Log("a");
            rb.velocity = new Vector2(rb.velocity.x, 0);
            rb.gravityScale = 0;

        }
    }*/

    public void guardarCheckpoint(Vector2 puntoNuevo)
    {
        respawnPoint = new Vector3(puntoNuevo.x, puntoNuevo.y, transform.position.z);
        if (gameController != null)
        {
            gameController.ejecutarAudio(1, 0.05f);
        }
    }

    public void EstablecerRespawn(Vector3 punto)
    {
        respawnPoint = punto;
    }

    public void guardarNodo(GameObject nodoNuevo)
    {
        if (nodoNuevo == null)
        {
            return;
        }

        nodo = nodoNuevo;

        //El enganche se hace en el centro del collider del nodo (la punta del gancho),
        //no en el pivote del sprite.
        Collider2D colliderNodo = nodoNuevo.GetComponent<Collider2D>();
        nodoAnclajeLocal = colliderNodo != null ? colliderNodo.offset : Vector2.zero;

        spriteRenderer = nodo.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.507f, 0.5283019f, 0.5283019f, 1);
        }
    }

    public void quitarNodo()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }

        spriteRenderer = null;
        nodoAnclajeLocal = Vector2.zero;
        nodo = null;
    }

    public void ReiniciarEstado()
    {
        mState = States.Idle;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = gravedadInicial;

        lineRend.enabled = false;
        springJoint.enabled = false;
        springJoint.connectedBody = null;
        springJoint.connectedAnchor = Vector2.zero;
        quitarNodo();
    }

    private void muerteJugador()
    {
        if (Time.time < nextDeathTime)
        {
            return;
        }

        nextDeathTime = Time.time + 0.5f;

        ready = false;
        wait = false;

        ReiniciarEstado();
        transform.position = respawnPoint;

        if (correr != null)
        {
            correr.Pause();
        }

        if (venomControler != null)
        {
            venomControler.ReiniciarPeleaPorMuerte();
        }

        if (gameController != null)
        {
            gameController.restartOffset();
            gameController.restartVision();
            gameController.restartShake();
            gameController.muerteJugador();
        }
    }

    private void crearCorrer()
    {
        if (correrAudio == null)
        {
            return;
        }

        correr = gameObject.AddComponent<AudioSource>();
        correr.loop = true;
        correr.clip = correrAudio;
        correr.volume = 0.3f;
        correr.playOnAwake = true;
        correr.Play();
        correr.Pause();
    }
}
