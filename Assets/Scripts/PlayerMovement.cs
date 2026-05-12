using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Vector2 checkpointPos;
    private Rigidbody2D rb;
    public float speed = 5;
    public float jump = 5;
    float moveVelocity;
    private Animator anim;
    private int direction = 1;
    public int playerhealth = 100;
    public int currenthealth;
    public int playerdamage = 25;
    [SerializeField] [Range(1f, 3f)] private float swingTimeoutDuration;
    private float swingTimeout;
    [SerializeField] [Range(1f, 3f)] private float jumpTimeoutDuration;
    private Transform enemy;
    private Transform boss;
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private bool grounded;
    public float detectionRange = 3f;
    public HealthBar healthBar;
   

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        swingTimeout = 0f;
        enemy = GameObject.FindGameObjectWithTag("Enemy").transform;
        boss = GameObject.FindGameObjectWithTag("Boss").transform;
        currenthealth = playerhealth;
        healthBar = FindObjectOfType<HealthBar>();
        checkpointPos = transform.position;
        
    }

    void Update()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
            //Jumping
            if (grounded)
            {
                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.W))
                {
                    rb.velocity = new Vector2(rb.velocity.x, jump);
                }
                anim.SetBool("isJump", false);
            }
            else if (!grounded)
            {
                anim.SetBool("isRun", false);
                anim.SetBool("isJump", true);
            }

            //Attacking
            if (Input.GetKeyDown(KeyCode.Space) && swingTimeout <= 0f)
            {
                Swing();
                if (enemy != null)
                {
                    if (Vector2.Distance(transform.position, enemy.position) < detectionRange)
                    {
                        AttackEnemy();
                    }
                }
                if (boss != null)
                {
                    if (Vector2.Distance(transform.position, boss.position) < detectionRange)
                    {
                        AttackBoss();
                    }
                }
            }

            swingTimeout -= Time.deltaTime;
            
            moveVelocity = 0;

            //Left Right Movement
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                moveVelocity = -speed;
                if (direction == 1)
                {
                    transform.localScale *= new Vector2(-1, 1);
                    direction = -1;
                }
                if (grounded)
                    anim.SetBool("isRun", true);

            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                moveVelocity = speed;
                if (direction == -1)
                {
                    transform.localScale *= new Vector2(-1, 1);
                    direction = 1;
                }
                if (grounded)
                    anim.SetBool("isRun", true);
            }
            else
            {
                anim.SetBool("isRun", false);
            }

            rb.velocity = new Vector2(moveVelocity, rb.velocity.y);
      
    }
    //Check if Grounded
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            grounded = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            grounded = false;
        }
    }

    //Deal damage to enemy
    public void AttackEnemy()
    { 
            Enemy enem = enemy.GetComponent<Enemy>();
        if (enemy != null)
        {
            enem.TakeDamage(playerdamage);
            Debug.Log("enemy hit: -" + playerdamage + " HP");
        }
        else
        {
            Debug.Log("Enemy is null");
        }
    }

    //Deal damage to final boss
    public void AttackBoss()
    {
        Boss evilWizard = boss.GetComponent<Boss>();
        if (boss != null)
        {
            evilWizard.TakeDamage(playerdamage);
            Debug.Log("boss hit: -" + playerdamage + " HP");
        }
        else
        {
            Debug.Log("Boss is null");
        }
    }

    //Swing weapon animation
    void Swing()
    {
        swingTimeout = swingTimeoutDuration;
        anim.SetTrigger("attack");
    }

    //Take damage
    public void PlayerTakeDamage(int damageAmount)
    {
        Debug.Log("Player took damage: " + damageAmount);
        anim.SetBool("hurt", true);
        currenthealth -= damageAmount;
        UpdateHealthBar();
        Debug.Log(currenthealth);

        if (currenthealth <= 0)
        {
            Die();
        }
    }

    //Die
    public void Die()
    {
        Debug.Log("You died");
        anim.SetBool("die", true);
        StartCoroutine(Respawn(0.5f));
    }


    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar();
        }
    }

    public void UpdateCheckpoint(Vector2 pos)
    {
        checkpointPos = pos;
    }

    //Respawn according to checkpoint position
    IEnumerator Respawn(float duration)
    {
        rb.velocity = new Vector2(0, 0);
        yield return new WaitForSeconds(duration);
        transform.position = checkpointPos;
        anim.SetBool("idle", true);
        currenthealth = playerhealth;
    }

    //Get blessing from the tree
    public void getTreeBlessing()
    {
        playerhealth = 200;
        currenthealth = playerhealth;
        playerdamage = 35;
    }
}
   