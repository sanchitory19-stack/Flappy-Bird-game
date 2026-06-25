using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class pipemovescript : MonoBehaviour
{
    public float movespeed=5;
    public float deadzone=-12;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left*movespeed) * Time.deltaTime;

        if (transform.position.x < deadzone){
            Debug.Log("pipe deleted");
            Destroy(gameObject);
        }
    }
}
