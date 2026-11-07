using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brazos1 : MonoBehaviour
{
    Player1 playerScript;
    float numeroNodos;

    // Start is called before the first frame update
    void Start()
    {
        playerScript = FindObjectOfType(typeof(Player1)) as Player1;
        numeroNodos = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Si colisiona con un nodo guardamos el objeto
        if (collision.tag == "Nodo")
        {
            numeroNodos++;
            if (playerScript != null && playerScript.mState != Player1.States.Swing)
            {
                playerScript.guardarNodo(collision.gameObject);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (playerScript != null && numeroNodos == 1 && collision.tag == "Nodo" && playerScript.mState != Player1.States.Swing)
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
