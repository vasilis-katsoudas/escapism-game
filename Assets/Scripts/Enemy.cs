using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyhealth = 70;
    public float detectionRange = 2f;
    public float attackCooldown = 3f;
    public int enemyDamage = 20;
    private Animator enemyAnimator;
    public float destroyDelay = 0.5f;
    private Transform player;
    private bool canAttack = true;
    private bool alive = true;

    void Start()
    {
        enemyAnimator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;      
    }

    void Update()
    {
        if (alive && player != null && Vector2.Distance(transform.position, player.position) < detectionRange && canAttack)
        {
            AttackPlayer();
        }
    }

    public void TakeDamage(int damageAmount)
    {
        Debug.Log("Enemy took damage: " + damageAmount);
        enemyhealth -= damageAmount;
        if (enemyhealth > 0)
        {
            enemyAnimator.SetBool("Hurt", true);
            Debug.Log("Current enemy health: " + enemyhealth);
        }
        else if (enemyhealth <= 0)
        {
            alive = false;
            Die();
        }
    }

    public void AttackPlayer()
    {
        Debug.Log("Enemy attacks player");
        enemyAnimator.SetBool("Attack", true);
        Player wizard = player.GetComponent<Player>();
        if (player != null)
        {
            wizard.PlayerTakeDamage(enemyDamage);
        }
        canAttack = false;
        Invoke("ResetAttackCooldown", attackCooldown);
    }

    void Die()
    {
        enemyAnimator.SetBool("Death", true);
        Invoke("DestroyObject", destroyDelay);
    }

    void ResetAttackCooldown()
    {
        canAttack = true;
    }

    void DestroyObject()
    {
        Destroy(gameObject);
    }

}