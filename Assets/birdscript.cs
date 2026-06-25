using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class birdscript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool BirdIsAlive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)==true && BirdIsAlive==true)
        {
            myRigidbody.linearVelocity=Vector2.up*flapStrength;
        }

        if(Input.GetKeyDown(KeyCode.Space)==true && BirdIsAlive==false)
        {
            logic.restart();
        }

        if (transform.position.y>=7 || transform.position.y<=-7){
            logic.gameover();
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameover();
        BirdIsAlive = false;
    }

    
}
