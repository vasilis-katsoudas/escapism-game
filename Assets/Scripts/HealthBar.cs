using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{

    public Slider healthBar;
    private Player player;

    void Start()
    {
        healthBar = GetComponent<Slider>();
        player = FindObjectOfType<Player>();
        healthBar.value = player.playerhealth;
    }

    void Update()
    {
        healthBar.value = player.currenthealth;
    }

    public void UpdateHealthBar()
    {
        if (healthBar != null && player != null)
        {
            healthBar.value = player.currenthealth / player.playerhealth;
        }
    }
}
