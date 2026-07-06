using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Ganimet Ayarları")]
    public GameObject lootPrefab; 
    public float lootDropDelay = 0.5f; // YENİ: Animasyonun bitmesini bekleme süresi

    private Animator anim;
    private bool isOpened = false;

    void Start()
    {
        // Sandığın üzerindeki Animator'ü otomatik bulur, sürüklemene gerek kalmaz
        anim = GetComponent<Animator>(); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            isOpened = true; 
            
            if (anim != null) 
            {
                anim.SetTrigger("Open"); 
            }

            // Ganimeti hemen değil, 'lootDropDelay' saniye sonra çıkart
            Invoke("DropLoot", lootDropDelay);
        }
    }

    // YENİ: Gecikmeli olarak çalışacak eşya fırlatma fonksiyonu
    void DropLoot()
    {
        if (lootPrefab != null)
        {
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
            Instantiate(lootPrefab, spawnPosition, Quaternion.identity);
        }
    }
}