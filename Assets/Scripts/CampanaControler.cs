using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampanaControler : MonoBehaviour
{
    private static float posicion = 0;

    public static Vector2 posInicial;
    private Vector2 pos1;
    private Vector2 pos2;
    private Vector2 pos3;
    private Vector2 pos4;
    private Vector2 pos5;

    private static GameObject campana;


    void Start()
    {
        campana = GameObject.Find("Campana_final");

        posInicial = new Vector2(8.5f, -0.5f);
        pos1 = new Vector2(24f, -0.5f);
        pos2 = new Vector2(16, 8);
        pos3 = new Vector2(-4, 6.5f);
        pos4 = new Vector2(26, 13);
        pos5 = new Vector2(-7, -2);

    }


    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            VenomControler.venomRestarVidas();
            posicion++;

            switch (posicion)
            {
                case 1:
                    campana.transform.position = pos1;
                    break;
                case 2:
                    campana.transform.position = pos2;
                    break;
                case 3:
                    campana.transform.position = pos3;
                    break;
                case 4:
                    campana.transform.position = pos4;
                    break;
                case 5:
                    campana.transform.position = pos5;
                    break;
                default:
                    Destroy(campana);
                    break;
            }
        }
    }

    public static void RestartPosition()
    {
        posicion = 0;
    }
}
