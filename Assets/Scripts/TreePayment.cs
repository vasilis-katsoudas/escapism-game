using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TreePayment : MonoBehaviour
{
    private GameManager gameManager;
    private Transform player;
    public GameObject warningText;
    public GameObject treePayment;
    private bool paid = false;

    private void Start()
    {
        gameManager = GameManager.instance;
        player = GameObject.FindGameObjectWithTag("Player").transform;
        warningText = GameObject.FindGameObjectWithTag("WarningText");
        warningText.SetActive(false);
        treePayment = GameObject.FindGameObjectWithTag("TreePayment");
    }

    //exchange gems for tree blessing
    public void PayTree()
    {
        if (gameManager.ShowGems() >= 60)
        {
            gameManager.Pay(60);
            Player wizard = player.GetComponent<Player>();
            wizard.getTreeBlessing();
            paid = true;
            if (paid)
            treePayment.SetActive(false);
            
        } else
        {
            warningText.SetActive(true);
        }
    }

    //exit the deal window
    public void ExitPayment()
    {
        treePayment.SetActive(false);
        warningText.SetActive(false);
    }

    public void ActivateTreeShop()
    {
        if (paid == false)
        treePayment.SetActive(true);
    }

    public void DeactivateTreeShop()
    {
        treePayment.SetActive(false);
    }
}
