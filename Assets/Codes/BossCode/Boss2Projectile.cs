using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss2Projectile : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 25;
    public float lifeTime = 3f;
    private Rigidbody2D rb;

    public void Setup(float direction)
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.velocity = new Vector2(speed * direction, 0);
        
        // Görselin yönünü fırlatıldığı tarafa çevirir
        transform.localScale = new Vector3(-direction, 1, 1); 
        
        Destroy(gameObject, lifeTime);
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
            Destroy(gameObject);
        }
    }
}