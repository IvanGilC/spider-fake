using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrazosScript : MonoBehaviour
{
    Player playerScript;
    float numeroNodos;

    // Start is called before the first frame update
    void Start()
    {
        playerScript = FindObjectOfType(typeof(Player)) as Player;
        numeroNodos = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playerScript != null)
        {
            playerScript.ComprobarTriggerMuerte(collision);
        }

        //Si colisiona con un nodo guardamos el objeto
        if (collision.tag == "Nodo")
        {
            numeroNodos++;
            if (playerScript != null && playerScript.mState != Player.States.Swing)
            {
                playerScript.guardarNodo(collision.gameObject);
                SpriteRenderer spriteNodo = collision.gameObject.GetComponent<SpriteRenderer>();
                if (spriteNodo != null)
                {
                    spriteNodo.color = Color.black;
                }
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (playerScript != null)
        {
            playerScript.ComprobarTriggerMuerte(collision);
        }

        if (playerScript != null && numeroNodos == 1 && collision.tag == "Nodo" && playerScript.mState != Player.States.Swing)
        {
            playerScript.guardarNodo(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Nodo")
        {
            numeroNodos--;
            //Si pierde la colision con un nodo, y no se esta balanceando actualmente, quitamos ese nodo
            if (playerScript != null && !Input.GetKey("c") && numeroNodos == 0)
            {
                playerScript.quitarNodo();
            }
        }
        
    }
}
