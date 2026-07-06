using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int deger = 1; // Altının puan değeri

    [Header("Ses Ayarı (YENİ)")]
    public AudioClip coinSound; // Coin toplama ses klibi

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // --- SESİ ALTI YOK OLSA BİLE ÇALACAK ŞEKİLDE TETİKLİYORUZ ---
            if (coinSound != null)
            {
                // Altının olduğu tam pozisyonda (transform.position) sesi patlatır
                AudioSource.PlayClipAtPoint(coinSound, transform.position);
            }

            // Veritabanı ve Ekranda (UI) göstermek için LevelManager'a haber ver
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.AltinTopla(deger); 
            }

            // İHTİMAL 1: Karakter Level 3 karakteri mi?
            PlayerController3 player3Script = other.GetComponent<PlayerController3>();
            if (player3Script != null)
            {
                player3Script.AddCoin(); 
                Destroy(gameObject); 
                return; 
            }

            // İHTİMAL 2: Karakter Level 2 karakteri mi?
            PlayerController2 player2Script = other.GetComponent<PlayerController2>();
            if (player2Script != null)
            {
                player2Script.AddCoin(); 
                Destroy(gameObject); 
                return; 
            }

            // İHTİMAL 3: Karakter Level 1 karakteri mi?
            PlayerController player1Script = other.GetComponent<PlayerController>();
            if (player1Script != null)
            {
                player1Script.AddCoin(); 
                Destroy(gameObject); 
            }
        }
    }
}