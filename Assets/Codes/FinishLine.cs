using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Sahne numarasını okuyabilmek için

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // --- LEVEL KİLİDİ AÇMA SİSTEMİ ---
            // Mevcut sahnenin numarasını al (Örn: Level 1 ise 1)
            int currentLevel = SceneManager.GetActiveScene().buildIndex;
            
            // Hafızadaki ulaşılan level değerini al (Yoksa 1 kabul et)
            int ulasilanLevel = PlayerPrefs.GetInt("UlasilanLevel", 1);
            
            // Eğer oyuncu kendi sınırındaki leveli bitiriyorsa, sınırı 1 artır ve kaydet
            if (currentLevel >= ulasilanLevel)
            {
                PlayerPrefs.SetInt("UlasilanLevel", currentLevel + 1);
                PlayerPrefs.Save(); // Değişiklikleri anında diske kaydeder
            }
            // ------------------------------------------------

            // 1. Victory ekranını aç
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.ShowVictory();
            }

            // 2. Karakterin fiziksel hızını sıfırla
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }

            // 3. Karakterin animasyonunu durdur
            Animator anim = collision.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetFloat("Speed", 0);
                anim.SetBool("isJumping", false);
            }

            // 4. Karakterin kontrol kodlarını kapat (Hangi level karakteriyse onu devredışı bırakır)
            PlayerController p1 = collision.GetComponent<PlayerController>();
            if (p1 != null) p1.enabled = false;

            PlayerController2 p2 = collision.GetComponent<PlayerController2>();
            if (p2 != null) p2.enabled = false;

            // GÜNCELLENEN KISIM: Level 3 karakteri çizgiden geçince onun da hareket kodunu dondurur
            PlayerController3 p3 = collision.GetComponent<PlayerController3>();
            if (p3 != null) p3.enabled = false;
        }
    }
}