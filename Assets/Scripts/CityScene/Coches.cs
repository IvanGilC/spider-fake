using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Coches : MonoBehaviour
{

    Transform reachPoint;
    public float speed;
    GameController gameController;
    ControladorVolumenes volumenes;

    // Start is called before the first frame update
    void Start()
    {
        GameObject objetivo = GameObject.FindGameObjectWithTag("ReachPoint");
        if (objetivo != null)
        {
            reachPoint = objetivo.transform;
        }

        gameController = FindObjectOfType<GameController>();
        volumenes = FindFirstObjectByType<ControladorVolumenes>();
    }

    // Update is called once per frame
    void Update()
    {
        if (reachPoint == null)
        {
            Destroy(this.gameObject);
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, reachPoint.position, speed * Time.deltaTime);
        if(transform.position == reachPoint.position)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player" && gameController != null)
        {
            gameController.ejecutarAudio(0, volumenes != null ? volumenes.volumenBocina : 0.03f);
        }
    }
}
