using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerM : MonoBehaviour
{

    public int playerhealth;

    void Start()
    {


    }

    void Update()
    { }


    public void PlayerTakeDamage(int damageAmount)
    {
        Debug.Log("Player took damage: " + damageAmount);
        playerhealth -= damageAmount;

        if (playerhealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("You died");
        //GameManager.instance.GameOver();
        Destroy(gameObject);

    }
}