using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossArcProjectile : MonoBehaviour
{
    public float throwForceX = 5f; 
    public float throwForceY = 8f; 
    public int damage = 30; 
    public float lifeTime = 4f;

    private Rigidbody2D rb;
    private float startDirection; // X ekseni yansımasını hafızada tutmak için

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime);
    }

    public void Setup(float direction)
    {
        rb.gravityScale = 2f; 
        
        // Havan topuna çapraz bir itme kuvveti veriyoruz
        rb.AddForce(new Vector2(throwForceX * direction, throwForceY), ForceMode2D.Impulse);
        
        // Y eksenine göre yansıma işlemi: direction yerine -direction kullanıyoruz.
        // Böylece mermi sola giderken (-1) resim sağa (1) dönecek, kuyruk arkada kalacak!
        startDirection = -direction; 
        transform.localScale = new Vector3(startDirection, 1, 1);
    }

    void Update()
    {
        // MERMİNİN DÜŞÜŞ KONTROLÜ
        if (rb != null)
        {
            if (rb.velocity.y < -0.1f)
            {
                // Düşerken Y'yi -1 yap (Baş aşağı döner) ve ayarladığımız X yansımasını (startDirection) koru
                transform.localScale = new Vector3(startDirection, -1, 1);
            }
            else
            {
                // Çıkarken orijinal Y kalsın ve ayarladığımız X yansımasını koru
                transform.localScale = new Vector3(startDirection, 1, 1);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Player"))
        {
            PlayerController p1 = hitInfo.GetComponent<PlayerController>();
            PlayerController2 p2 = hitInfo.GetComponent<PlayerController2>();
            
            if (p1 != null) p1.TakeDamage(damage);
            if (p2 != null) p2.TakeDamage(damage);
            
            Destroy(gameObject);
        }
        else if (hitInfo.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            // Yere çarparsa yok ol
            Destroy(gameObject); 
        }
    }
}