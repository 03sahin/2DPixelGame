using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 5; // Kutudan çıkacak yedek mermi sayısı

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. İhtimal: Değen kişi Level 3 Karakteri mi?
            PlayerController3 player3 = other.GetComponent<PlayerController3>();
            if (player3 != null)
            {
                player3.AddAmmo(ammoAmount);
                Destroy(gameObject);
                return; // Mermiyi aldıysa alt satırlara inmeden kodu bitir
            }

            // 2. İhtimal: Değen kişi Level 2 Karakteri mi?
            PlayerController2 player2 = other.GetComponent<PlayerController2>();
            if (player2 != null)
            {
                player2.AddAmmo(ammoAmount);
                Destroy(gameObject);
            }
        }
    }
}