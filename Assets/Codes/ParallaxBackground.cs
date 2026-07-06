using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private float startingPos;
    private Transform cam;

    [Header("Parallax Ayarı")]
    [Tooltip("0 = Normal durur (Zemin), 1 = Kamerayla aynı hızda gider (Gökyüzü)")]
    public float parallaxMultiplier; 

    void Start()
    {
        // Başlangıç pozisyonunu ve kamerayı hafızaya alıyoruz
        startingPos = transform.position.x;
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        // Kameranın hareketine göre objenin gitmesi gereken mesafeyi hesaplıyoruz
        float distance = cam.position.x * parallaxMultiplier;

        // Objenin pozisyonunu güncelliyoruz (Sadece X ekseninde kaydırıyoruz)
        transform.position = new Vector3(startingPos + distance, transform.position.y, transform.position.z);
    }
}