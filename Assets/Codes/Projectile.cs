using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 20f;    
    public int damage = 25;      
    public float lifeTime = 5f;  // 5 saniye sonra silinme süresi

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Mermiyi namlunun baktığı yöne (ileri) doğru fırlat.
        rb.velocity = transform.right * speed;

        // Herhangi bir yere çarpmazsa 5 saniye sonra hiyerarşiden sil.
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. İHTİMAL: Vurduğumuz şey Normal Düşman ise
        EnemyController normalEnemy = other.GetComponent<EnemyController>();
        if (normalEnemy != null)
        {
            // Düşmana hasar verirken bunun bir mermi olduğunu (false) belirtiyoruz (20 puan)
            normalEnemy.TakeDamage(damage, false);
            Destroy(gameObject);
            return; // Çarpma işlemi bitti, kodu burada kes
        }

        // 2. İHTİMAL: Vurduğumuz şey Bölüm 1 Boss'u ise
        BossLevel1Controller boss1 = other.GetComponent<BossLevel1Controller>();
        if (boss1 != null)
        {
            boss1.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // 3. İHTİMAL: Vurduğumuz şey Bölüm 2 Boss'u ise
        BossLevel2Controller boss2 = other.GetComponent<BossLevel2Controller>();
        if (boss2 != null)
        {
            boss2.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // GÜNCELLENEN KISIM - 4. İHTİMAL: Vurduğumuz şey Bölüm 3 Boss'u ise
        BossLevel3Controller boss3 = other.GetComponent<BossLevel3Controller>();
        if (boss3 != null)
        {
            boss3.TakeDamage(damage); // Level 3 Boss'una mermi hasarı işler
            Destroy(gameObject);      // Mermiyi yok et
            return;
        }
        
        // Vurduğumuz şey Zemin/Duvar ise
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}