using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public int bossHealth = 150;
    public float detectionRange = 2f;
    public float attackCooldown = 3f;
    public int enemyDamage = 30;
    private Animator enemyAnimator;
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

    //take damage
    public void TakeDamage(int damageAmount)
    {
        Debug.Log("Enemy took damage: " + damageAmount);
        bossHealth -= damageAmount;
        if (bossHealth > 0)
        {
            enemyAnimator.SetBool("Hurt", true);
            Debug.Log("Current enemy health: " + bossHealth);
        }
        else if (bossHealth <= 0)
        {
            alive = false;
            Die();
        }
    }

    //attack player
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

    //die
    private void Die()
    {
        enemyAnimator.SetBool("Death", true);
        Explode();
    }

    //explode animation and transform
    private void Explode()
    {
        enemyAnimator.SetBool("Explode", true);
        alive = false;
    }

    //check status
    public bool status()
    {
        return alive;
    }

    void ResetAttackCooldown()
    {
        canAttack = true;
    }

}
