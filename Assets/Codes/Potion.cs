using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Potion : MonoBehaviour
{
    public int healAmount = 20; // İksirin vereceği can miktarı

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Eğer iksire değen objenin Tag'i "Player" ise
        if (other.CompareTag("Player"))
        {
            // İHTİMAL 1: Karakter Level 3 karakteri mi?
            PlayerController3 player3Script = other.GetComponent<PlayerController3>();
            if (player3Script != null)
            {
                player3Script.Heal(healAmount); 
                Destroy(gameObject); 
                return; 
            }

            // İHTİMAL 2: Karakter Level 2 karakteri mi?
            PlayerController2 player2Script = other.GetComponent<PlayerController2>();
            if (player2Script != null)
            {
                player2Script.Heal(healAmount); 
                Destroy(gameObject); 
                return; 
            }

            // İHTİMAL 3: Karakter Level 1 karakteri mi?
            PlayerController player1Script = other.GetComponent<PlayerController>();
            if (player1Script != null)
            {
                player1Script.Heal(healAmount); 
                Destroy(gameObject); 
            }
        }
    }
}