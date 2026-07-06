using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet4Controller : MonoBehaviour
{
    [Header("Mermi Ayarları")]
    public float throwForceX = 10f; // Yatay fırlatma hızı
    public float throwForceY = 8f; // Dikey fırlatma hızı (Yükselme gücü)
    public float lifeTime = 4f;    // Havada ne kadar kalacağı

    private Rigidbody2D rb;

    void Awake()
    {
        // Rigidbody2D bileşenini alıyoruz (Havada süzülmesi için fizik motoru)
        rb = GetComponent<Rigidbody2D>();
        
        // Mermi 4 saniye sonra otomatik olarak kaybolsun (Hafıza tasarrufu)
        Destroy(gameObject, lifeTime);
    }

    // Mermi oluşturulduğunda bu fonksiyon çağrılarak fırlatma yönü verilir
    public void Launch(bool facingRight)
    {
        float directionX = facingRight ? 1f : -1f; // Boss'un baktığı yöne göre 1 veya -1

        // Mermiyi oluştururken Sprite Editor'deki Pivot noktası 'Center' (Tam orta) olduğundan emin ol.
        // Yansıma (Flip) işlemi Pivot noktasına göre yapılır.
        
        // Merminin görselini, fırlatılma yönüne göre (Facing Right) X ekseninde yansıtıyoruz (X scale -1).
        // Böylece resim sola fırlatılırken kırmızı kuyruk her zaman arkada kalacak.
        transform.localScale = new Vector3(-directionX, 1, 1);

        // Merminin dikey ve yatay hızını RigidBody'ye ekliyoruz (Gravity bu hızı zamanla düşürüp yayı oluşturacak).
        rb.velocity = new Vector2(throwForceX * directionX, throwForceY);
    }

    void Update()
    {
        // --- YANSIMA (X EKSENİNE GÖRE FİZİKSEL YANSIMA) MEKANİĞİ ---
        // rb.velocity.y, merminin dikey hızıdır. 
        // Hızın 0'dan küçük olması demek, tepe noktasını (Apex) geçmiş ve düşüşe geçmiş demektir.
        
        if (rb != null && rb.velocity.y < -0.1f)
        {
            // DÜŞÜŞ ANI: Resmin X eksenine göre yansımasını (Flip Y) alıyoruz.
            // transform.localScale.x, Launch fonksiyonunda ayarladığımız X yönünü (yansımış halini) koruyor.
            // transform.localScale.y = -1 diyerek kırmızı kuyruğun yukarı bakmasını sağlıyoruz.
            transform.localScale = new Vector3(transform.localScale.x, -1, 1);
        }
        else
        {
            // YÜKSELİŞ ANI: Mermi yukarı çıkarken veya tepe noktasındayken (v.y >= 0).
            // Y scale değerini 1 (orijinal) yapıyoruz.
            transform.localScale = new Vector3(transform.localScale.x, 1, 1);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Mermi oyuncuya veya zemine çarparsa yok olmalı (İsteğe bağlı hasar kodu eklenebilir).
        if (other.CompareTag("Player") || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
