using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStraightProjectile : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 15;
    public float lifeTime = 3f;
    
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime); // 3 saniye sonra kaybolur
    }

    public void Setup(float direction)
    {
        rb.gravityScale = 0; // Düz gideceği için yerçekimi yok
        
        // Merminin fiziksel olarak gideceği yön
        rb.velocity = new Vector2(speed * direction, 0);
        
        // GÖRSEL YANSIMA (Y eksenine göre)
        // Kuyruğun arkada kalması için merminin X ölçeğini (-direction) yapıyoruz
        transform.localScale = new Vector3(-direction, 1, 1);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Player"))
        {
            PlayerController p1 = hitInfo.GetComponent<PlayerController>();
            PlayerController2 p2 = hitInfo.GetComponent<PlayerController2>();
            
            if (p1 != null) p1.TakeDamage(damage);
            if (p2 != null) p2.TakeDamage(damage);
            
            Destroy(gameObject); // Oyuncuya çarpınca yok ol
        }
        else if (hitInfo.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject); // Duvara çarpınca yok ol
        }
    }
}