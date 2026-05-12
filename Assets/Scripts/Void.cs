using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Void : MonoBehaviour
{

    public Transform player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    
    void Update()
    {
        
       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //check if the player collided with the void
        if (other.CompareTag("Player"))
        {
            Player Wizard = player.GetComponent<Player>();
            Wizard.Die();
        }
    }
}
