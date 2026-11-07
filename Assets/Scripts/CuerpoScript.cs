using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuerpoScript : MonoBehaviour
{

    Player playerScript;
    GameController gameController;

    // Start is called before the first frame update
    void Start()
    {
        playerScript = FindObjectOfType(typeof(Player)) as Player;
        gameController = FindObjectOfType(typeof(GameController)) as GameController;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Checkpoint")
        {
            playerScript.guardarCheckpoint(collision.transform.position);
        }

        if (collision.tag == "Carretera")
        {
            gameController.establecerLuz(true);
        }

        if (collision.tag == "Coleccionable")
        {
            gameController.coleccionableTake();
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Carretera")
        {
            gameController.establecerLuz(false);
        }
    }
}
