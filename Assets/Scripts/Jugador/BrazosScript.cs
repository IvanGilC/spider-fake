using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrazosScript : MonoBehaviour
{
    Player playerScript;
    int numeroNodos;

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

        if (collision.tag == "Nodo")
        {
            numeroNodos++;
            GuardarNodoMasCercano(collision);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (playerScript != null)
        {
            playerScript.ComprobarTriggerMuerte(collision);
        }

        // El radio de los brazos toca varios ganchos a la vez. Siempre se
        // selecciona el mas cercano, no el ultimo que entro en la trigger.
        if (collision.tag == "Nodo")
        {
            GuardarNodoMasCercano(collision);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Nodo")
        {
            numeroNodos = Mathf.Max(0, numeroNodos - 1);

            if (playerScript == null)
                return;

            if (playerScript.EsNodoActual(collision.gameObject) &&
                playerScript.mState != Player.States.Swing)
            {
                playerScript.quitarNodo();
            }
            else if (numeroNodos == 0 && !Input.GetKey("c"))
            {
                playerScript.quitarNodo();
            }
        }
    }

    private void GuardarNodoMasCercano(Collider2D collision)
    {
        if (playerScript == null || playerScript.mState == Player.States.Swing)
            return;

        float distancia = Vector2.Distance(
            playerScript.transform.position,
            collision.ClosestPoint(playerScript.transform.position));

        playerScript.guardarNodo(collision.gameObject, distancia);
    }

    // Lo llama Player al morir o reiniciar: el contador de la trigger no puede
    // quedar desincronizado respecto al nodo que tiene guardado el jugador.
    public void ReiniciarConteoNodos()
    {
        numeroNodos = 0;
    }
}
