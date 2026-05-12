using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    public Animator animator;

    [HideInInspector]
    public bool IsOpened;
    public float interactionDistance = 2f;

    public Rarity chestRarity;
    private Transform player;
    private GameManager gameManager;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        gameManager = GameManager.instance;
    }

    void Update()
    {
    if (Input.GetKeyDown(KeyCode.Space) && Vector2.Distance(transform.position, player.position) < interactionDistance)
        {
            Open();
        }
        
    }

    //open chest
    public void Open()
    {
        Debug.Log("Attempting to open the chest.");
        if (!IsOpened)
        {
            Debug.Log("Chest can be opened.");
            GiveGemsBasedOnRarity();
            IsOpened = true;
            animator.SetTrigger("IsOpened");
            if (gameManager != null)
            {
                int gemsToAdd = GetGemsBasedOnRarity();
                gameManager.AddGems(gemsToAdd);
            }
        }
    }

    //rewards based on chest rarity
    void GiveGemsBasedOnRarity()
    {
        Debug.Log("Giving gems based on rarity: " + chestRarity);

        int gemsToGive = 0;

        switch (chestRarity)
        {
            case Rarity.Wooden:
                gemsToGive = 10;

                break;
            case Rarity.Silver:
                gemsToGive = 20;
                break;
            case Rarity.Gold:
                gemsToGive = 30;
                break;
            default:
                break;
        }

        Debug.Log("Gave " + gemsToGive + " gems to the player.");
    }

    //get gems method
    private int GetGemsBasedOnRarity()
    {
        switch (chestRarity)
        {
            case Rarity.Wooden:
                return 10;
            case Rarity.Silver:
                return 20;
            case Rarity.Gold:
                return 30;
            default:
                return 0;
        }
    }

    
}

public enum Rarity
{
    Wooden,
    Silver,
    Gold
}