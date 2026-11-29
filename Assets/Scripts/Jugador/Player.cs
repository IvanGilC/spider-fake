using UnityEngine;

public class Player : MonoBehaviour
{
    public enum States { Idle, Walk, Jump, Climb, Swing, Climb_Not_Moving };
    public States mState;

    public Vector2 speed;
    public float moveX, moveY;
    public float gravedadInicial;
    public float maxSpeed;                      //Sin uso en este script (se conserva por el Inspector)
    public GameController gameController2;      //Sin uso en este script (se conserva por el Inspector)

    [Header("Debug")]
    [SerializeField] private bool inmortal = false;   //Marcala en el Inspector para que el jugador no muera

    [Header("Respawn")]
    [Tooltip("Segundos de invulnerabilidad después de morir. 0 = sin invulnerabilidad.")]
    [Min(0f)] [SerializeField] private float segundosInmortalidadTrasMuerte = 2f;

    public bool Inmortal
    {
        get { return inmortal; }
        set { inmortal = value; }
    }

    public float SegundosInmortalidadTrasMuerte
    {
        get { return segundosInmortalidadTrasMuerte; }
        set { segundosInmortalidadTrasMuerte = Mathf.Max(0f, value); }
    }

    //Incluye tanto el debug permanente como la invulnerabilidad temporal tras morir.
    public bool EnInmortalidad
    {
        get { return inmortal || Time.time < finInmortalidad; }
    }

    Rigidbody2D rb;
    GameController gameController;
    VenomControler venomControler;
    BrazosScript brazos;
    float finInmortalidad;

    //Capas (se calculan una sola vez)
    int mascaraEscalable, mascaraCoche, mascaraMuerte, capaMuerte;

    //Audios
    AudioSource correr;
    public AudioClip correrAudio, vientoAudio;
    ControladorVolumenes volumenes;

    //Variables para balanceo
    private LineRenderer lineRend;
    private SpringJoint2D springJoint;
    public GameObject nodo;
    public Vector2 speedSwing;
    public Transform firePoint;
    SpriteRenderer spriteRenderer;
    Rigidbody2D nodoRb;
    Vector2 nodoAnclajeLocal = Vector2.zero;
    float distanciaNodoActual = float.MaxValue;

    //Variables para mirada
    bool ready, wait;
    string motivo;
    float pressTime, countdown;

    Animator s_animator;

    //Escalar
    BoxCollider2D boxColl;
    public Vector2 speedClimb;

    //Respawn y Checkpoints
    Vector3 respawnPoint;
    bool movimientoCongelado;
    bool cargandoEscena;

    private bool TocaEscalable
    {
        get { return boxColl.IsTouchingLayers(mascaraEscalable); }
    }

    private bool TocaCoche
    {
        get { return boxColl.IsTouchingLayers(mascaraCoche); }
    }

    void Awake()
    {
        //Se guarda aqui para que VenomControler.Start (que lo puede sobrescribir) siempre vaya despues.
        respawnPoint = transform.position;

        mascaraEscalable = LayerMask.GetMask("Escalable");
        mascaraCoche = LayerMask.GetMask("Coche");
        mascaraMuerte = LayerMask.GetMask("Muerte");
        capaMuerte = LayerMask.NameToLayer("Muerte");
    }

    void Start()
    {
        gameController = FindFirstObjectByType<GameController>();
        venomControler = FindFirstObjectByType<VenomControler>();
        volumenes = FindFirstObjectByType<ControladorVolumenes>();
        brazos = GetComponentInChildren<BrazosScript>();
        mState = States.Idle;
        rb = GetComponent<Rigidbody2D>();
        boxColl = GetComponentInChildren<BoxCollider2D>();
        rb.gravityScale = gravedadInicial;
        s_animator = GetComponent<Animator>();

        //Balanceo
        lineRend = GetComponent<LineRenderer>();
        springJoint = GetComponent<SpringJoint2D>();

        lineRend.positionCount = 2;
        lineRend.enabled = false;
        springJoint.enabled = false;
        nodo = null;

        //Mirada
        countdown = 2.0f;
        ready = false;
        wait = false;

        //Audio
        crearCorrer();
    }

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

        ActualizarEstado(TocaEscalable, TocaCoche);
        EjecutarEstado();

        //Si se sale de Idle con una mirada en curso (arriba/abajo), se cancela para que no se quede atascada.
        if (mState != States.Idle && ready)
        {
            ready = false;
            wait = false;
            if (gameController != null)
            {
                gameController.restartOffset();
            }
        }
    }

    // ---------- Maquina de estados: transiciones ----------

    private void ActualizarEstado(bool escalable, bool coche)
    {
        Vector2 vel = rb.linearVelocity;

        switch (mState)
        {
            case States.Idle:
                if (escalable && Input.GetKeyDown("x"))
                {
                    mState = States.Climb;
                }
                else if (IntentarEnganchar())
                {
                }
                else if (vel.y != 0.0f && !coche)
                {
                    mState = States.Jump;
                }
                else if ((vel.y == 0.0f && vel.x != 0.0f) || (coche && vel.x != 0.0f))
                {
                    mState = States.Walk;
                }
                break;

            case States.Walk:
                if (correr != null)
                {
                    correr.Pause();
                }

                if (escalable && Input.GetKeyDown("x"))
                {
                    mState = States.Climb;
                }
                else if (IntentarEnganchar())
                {
                }
                else if (vel.y != 0.0f && !escalable && !coche)
                {
                    mState = States.Jump;
                }
                else if (vel.y == 0.0f && vel.x == 0.0f)
                {
                    mState = States.Idle;
                }
                else if (correr != null)
                {
                    correr.UnPause();
                }
                break;

            case States.Jump:
                if (gameController != null)
                {
                    gameController.restartShake();
                }

                if (escalable && Input.GetKeyDown("x"))
                {
                    mState = States.Climb;
                }
                else if (IntentarEnganchar())
                {
                }
                else if ((vel.y == 0.0f && vel.x == 0.0f) || (coche && vel.x == 0.0f))
                {
                    mState = States.Idle;
                }
                else if ((vel.y == 0.0f && vel.x != 0.0f && !escalable) || (coche && vel.x != 0.0f))
                {
                    mState = States.Walk;
                }
                break;

            case States.Climb:
                if (vel.y == 0.0f)
                {
                    mState = States.Climb_Not_Moving;
                }

                if (!Input.GetKey("x") || !escalable)
                {
                    rb.gravityScale = gravedadInicial;
                    mState = EstadoSegunVelocidad();
                }
                break;

            case States.Climb_Not_Moving:
                if (vel.y != 0.0f)
                {
                    mState = States.Climb;
                }

                if (!Input.GetKey("x") || !escalable)
                {
                    rb.gravityScale = gravedadInicial;
                    mState = EstadoSegunVelocidad();
                }
                break;

            case States.Swing:
                if (!Input.GetKey("c"))
                {
                    if (gameController != null)
                    {
                        gameController.restartVision();
                    }

                    DesactivarBalanceo();
                    quitarNodo();
                    mState = EstadoSegunVelocidad();
                }
                break;
        }
    }

    //Estado al que se pasa al soltarse de una escalada o un balanceo.
    private States EstadoSegunVelocidad()
    {
        Vector2 vel = rb.linearVelocity;

        if (vel.y != 0.0f)
        {
            return States.Jump;
        }

        return vel.x == 0.0f ? States.Idle : States.Walk;
    }

    // ---------- Maquina de estados: comportamiento ----------

    private void EjecutarEstado()
    {
        switch (mState)
        {
            case States.Idle:
                s_animator.SetInteger("State", 0);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0.0f;

                if (Input.GetKeyDown("space"))
                {
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                }

                rb.linearVelocity = new Vector2(speed.x * moveX * Time.fixedDeltaTime, rb.linearVelocity.y);
                GestionarMirada();
                break;

            case States.Walk:
                if (correr != null)
                {
                    correr.UnPause();
                }

                s_animator.SetInteger("State", 1);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0.0f;
                Orientar(moveX);

                if (Input.GetKeyDown("space"))
                {
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                }

                rb.linearVelocity = new Vector2(speed.x * moveX * Time.fixedDeltaTime, rb.linearVelocity.y);
                break;

            case States.Jump:
                s_animator.SetInteger("State", 2);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0f;
                Orientar(moveX);

                if (gameController != null)
                {
                    if (rb.linearVelocity.y < -15)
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
            case States.Climb_Not_Moving:
                {
                    //Quieto en la pared se puede saltar siempre; moviendose, solo con la direccion vertical soltada.
                    bool quieto = mState == States.Climb_Not_Moving;

                    s_animator.SetInteger("State", quieto ? 4 : 3);
                    moveY = Input.GetAxisRaw("Vertical");
                    moveX = Input.GetAxisRaw("Horizontal");
                    rb.gravityScale = 0;

                    if (Input.GetKeyDown("space") && (quieto || moveY == 0))
                    {
                        rb.gravityScale = gravedadInicial;
                        rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                        mState = States.Jump;
                    }

                    rb.linearVelocity = new Vector2(0f, speedClimb.y * moveY * Time.fixedDeltaTime);
                }
                break;

            case States.Swing:
                if (nodo == null)
                {
                    DesactivarBalanceo();
                    mState = States.Jump;
                    break;
                }

                s_animator.SetInteger("State", 5);
                lineRend.enabled = true;
                springJoint.enabled = true;

                if (springJoint.connectedBody != nodoRb)
                {
                    springJoint.connectedBody = nodoRb;
                }

                springJoint.connectedAnchor = nodoAnclajeLocal;
                lineRend.SetPosition(0, firePoint.position);
                lineRend.SetPosition(1, nodo.transform.TransformPoint(nodoAnclajeLocal));

                if (gameController != null)
                {
                    gameController.balanceoCamera();
                }

                moveX = Input.GetAxisRaw("Horizontal");
                if (moveX != 0)
                {
                    rb.AddForce(new Vector2(speedSwing.x * moveX * Time.fixedDeltaTime, 0f));
                }

                if (Input.GetKeyDown("space"))
                {
                    DesactivarBalanceo();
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

    //Mirar hacia arriba o hacia abajo manteniendo la flecha (solo en Idle).
    private void GestionarMirada()
    {
        if (Input.GetKeyDown("down") && !ready)
        {
            IniciarMirada("down");
        }

        if (Input.GetKeyDown("up") && !ready)
        {
            IniciarMirada("up");
        }

        if (Input.GetKeyUp("down") || Input.GetKeyUp("up"))
        {
            ready = false;
            wait = false;
            if (gameController != null)
            {
                gameController.restartOffset();
            }
        }

        if (Time.time >= pressTime && ready && !wait)
        {
            if (gameController != null)
            {
                gameController.changeLookCamera(motivo, wait);
            }

            wait = true;
        }
    }

    private void IniciarMirada(string direccion)
    {
        pressTime = Time.time + countdown;
        ready = true;
        motivo = direccion;
    }

    private void Orientar(float direccion)
    {
        if (direccion == 0f)
        {
            return;
        }

        Vector3 escala = transform.localScale;
        escala.x = Mathf.Abs(escala.x) * Mathf.Sign(direccion);
        transform.localScale = escala;
    }

    // Se puede enganchar desde cualquier estado, no solo mientras se salta.
    private bool IntentarEnganchar()
    {
        if (nodo == null || mState == States.Swing || !Input.GetKeyDown("c"))
            return false;

        mState = States.Swing;

        if (gameController != null)
        {
            gameController.webConectada();
        }

        return true;
    }

    private void DesactivarBalanceo()
    {
        lineRend.enabled = false;
        springJoint.enabled = false;
        springJoint.connectedBody = null;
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

            if (correr != null)
            {
                correr.Pause();
            }
        }

        moveX = 0f;
        moveY = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    // ---------- Colisiones ----------

    private void OnCollisionEnter2D(Collision2D collision)
    {
        bool tocaCoche = TocaCoche;
        bool tocaMuerte = collision.gameObject.tag == "Muerte" || boxColl.IsTouchingLayers(mascaraMuerte);

        if (tocaMuerte && !tocaCoche)
        {
            muerteJugador();
        }

        if (collision.gameObject.tag == "PuretaBoss")
        {
            CargarEscenaUnaVez(Botones.FinalBossSceneName);
        }

        ComprobarVictoria(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ComprobarVictoria(collision);
    }

    private void ComprobarVictoria(Collision2D collision)
    {
        if (collision.gameObject.tag == "Victoria" && VenomControler.PuedeGanar())
        {
            CargarEscenaUnaVez(Botones.FinalSceneName);
        }
    }

    //OnCollisionStay se repite cada frame; asi la escena se pide una sola vez.
    private void CargarEscenaUnaVez(string escena)
    {
        if (cargandoEscena)
        {
            return;
        }

        cargandoEscena = true;
        Botones.CargarEscena(escena);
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

        if (EnInmortalidad || (venomControler != null && VenomControler.immortality))
        {
            return;
        }

        bool esMuerte = collision.gameObject.layer == capaMuerte ||
                        collision.CompareTag("Muerte") ||
                        collision.transform.root.CompareTag("Muerte");

        if (!esMuerte || TocaCoche)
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

    // ---------- Checkpoints, nodos y reinicio ----------

    public void guardarCheckpoint(Vector2 puntoNuevo)
    {
        respawnPoint = new Vector3(puntoNuevo.x, puntoNuevo.y, transform.position.z);
        if (gameController != null)
        {
            gameController.ejecutarAudio(1, volumenes != null ? volumenes.volumenCheckpoint : 0.05f);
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

        guardarNodo(nodoNuevo, Vector2.Distance(transform.position, nodoNuevo.transform.position));
    }

    public void guardarNodo(GameObject nodoNuevo, float distancia)
    {
        if (nodoNuevo == null)
        {
            return;
        }

        //Con varios ganchos dentro de la trigger, se conserva el mas cercano.
        if (nodo != null && distancia >= distanciaNodoActual)
            return;

        distanciaNodoActual = distancia;

        //Si habia otro nodo resaltado, se le quita el color para que no se quede gris.
        if (spriteRenderer != null && spriteRenderer.gameObject != nodoNuevo)
        {
            spriteRenderer.color = Color.white;
        }

        nodo = nodoNuevo;
        nodoRb = nodoNuevo.GetComponent<Rigidbody2D>();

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
        nodoRb = null;
        nodoAnclajeLocal = Vector2.zero;
        distanciaNodoActual = float.MaxValue;
        nodo = null;
    }

    public bool EsNodoActual(GameObject candidato)
    {
        return candidato != null && nodo == candidato;
    }

    public void ReiniciarEstado()
    {
        if (rb == null)
        {
            return;
        }

        mState = States.Idle;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = gravedadInicial;

        DesactivarBalanceo();
        springJoint.connectedAnchor = Vector2.zero;
        quitarNodo();

        if (brazos != null)
        {
            brazos.ReiniciarConteoNodos();
        }
    }

    private void muerteJugador()
    {
        //Durante la invulnerabilidad (o el final de la pelea) no se cuenta otra muerte.
        if (EnInmortalidad || (venomControler != null && VenomControler.immortality))
        {
            return;
        }

        finInmortalidad = Time.time + Mathf.Max(0f, segundosInmortalidadTrasMuerte);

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
            //No reiniciamos la pelea: se conservan vidas, fase y ataques en curso.
            venomControler.ReaccionarMuerteJugador();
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
        correr.volume = Mathf.Clamp01(volumenes != null ? volumenes.volumenCorrer : 0.3f);
        correr.playOnAwake = true;
        correr.Play();
        correr.Pause();
    }
}