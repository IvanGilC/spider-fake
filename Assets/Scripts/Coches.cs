using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Coches : MonoBehaviour
{

    Transform reachPoint;
    public float speed;
    GameController gameController;

    // Start is called before the first frame update
    void Start()
    {
        reachPoint = GameObject.FindGameObjectWithTag("ReachPoint").transform;
        gameController = FindObjectOfType<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, reachPoint.position, speed * Time.deltaTime);
        if(transform.position == reachPoint.position)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            gameController.ejecutarAudio(0,0.03f);
        }
    }
}
