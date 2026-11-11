using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player1 : MonoBehaviour
{
    public enum States { Idle, Walk, Jump, Climb, Swing };
    public States mState;
    Rigidbody2D rb;
    public Vector2 speed;
    public float moveX, moveY;
    public float gravedadInicial;
    public float maxSpeed;
    Vector2 velocidad = Vector2.zero;
    float nextDeathTime;

    //Variables para balanceo
    private LineRenderer lineRend;
    private SpringJoint2D springJoint;
    public GameObject nodo;
    public Vector2 speedSwing;
    public Transform firePoint;

    Animator s_animator;

    //Escalar
    BoxCollider2D boxColl;
    public Vector2 speedClimb;

    //Respawn y Checkpoints
    Vector2 respawnPoint;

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

        //Respawn
        respawnPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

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
                break;

            case States.Jump:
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
                break;

            case States.Walk:
                //animacion de Walk
                s_animator.SetInteger("State", 1);
                moveX = Input.GetAxisRaw("Horizontal");
                moveY = 0.0f;

                if (moveX < 0.0f)
                {
                    transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else if (moveX > 0.0f)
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
                rb.linearVelocity = new Vector2(speed.x * moveX * Time.fixedDeltaTime, rb.linearVelocity.y);
                break;

            case States.Climb:
                if (rb.linearVelocity.y == 0f)
                {
                    s_animator.SetInteger("State", 4);
                }
                else { s_animator.SetInteger("State", 3); }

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
                lineRend.SetPosition(0, firePoint.position);
                lineRend.SetPosition(1, nodo.transform.position);

                moveX = Input.GetAxisRaw("Horizontal");
                if (moveX != 0)
                {
                    rb.AddForce(new Vector2(speedSwing.x * moveX * Time.fixedDeltaTime, 0f));
                }

                if (Input.GetKeyDown("space"))
                {
                    lineRend.enabled = false;
                    springJoint.enabled = false;
                    springJoint.connectedBody = null;
                    quitarNodo();
                    rb.AddForce(new Vector2(speed.x * moveX * Time.fixedDeltaTime, speed.y * 1f * Time.fixedDeltaTime));
                    mState = States.Jump;
                }


                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        /*Debug.Log(collision.gameObject.transform.localEulerAngles.z);

        gameObject.transform.localEulerAngles = collision.gameObject.transform.localEulerAngles * -1;*/

        if (collision.gameObject.tag == "Muerte" || boxColl.IsTouchingLayers(LayerMask.GetMask("Muerte")))
        {
            muerteJugador();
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
        respawnPoint = puntoNuevo;
    }

    public void guardarNodo(GameObject nodoNuevo)
    {
        if (nodoNuevo == null)
        {
            return;
        }

        nodo = nodoNuevo;
    }

    public void quitarNodo()
    {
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
        quitarNodo();
    }

    private void muerteJugador()
    {
        if (Time.time < nextDeathTime)
        {
            return;
        }

        nextDeathTime = Time.time + 0.5f;

        ReiniciarEstado();
        transform.position = respawnPoint;
    }


}
