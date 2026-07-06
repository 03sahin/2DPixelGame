using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    public Button level2Button; // Inspector'dan Level 2 butonunu sürükle
    public Button level3Button; // GÜNCELLENDİ: Inspector'dan Level 3 butonunu sürükle

    void Start()
    {
        // Hafızadan hangi levelde kaldığımızı oku (Varsayılan 1)
        int ulasilanLevel = PlayerPrefs.GetInt("UlasilanLevel", 1);

        // --- LEVEL 2 KİLİT KONTROLÜ ---
        if (level2Button != null)
        {
            if (ulasilanLevel < 2)
            {
                level2Button.interactable = false; // Butonu tıklanamaz yapar
                level2Button.GetComponent<Image>().color = Color.gray; // Butonu gri yapar
            }
            else
            {
                level2Button.interactable = true;
                level2Button.GetComponent<Image>().color = Color.white; // Butonu normal rengine döndürür
            }
        }

        // --- LEVEL 3 KİLİT KONTROLÜ (GÜNCELLENDİ) ---
        if (level3Button != null)
        {
            if (ulasilanLevel < 3)
            {
                level3Button.interactable = false; // Butonu tıklanamaz yapar
                level3Button.GetComponent<Image>().color = Color.gray; // Butonu gri yapar
            }
            else
            {
                level3Button.interactable = true;
                level3Button.GetComponent<Image>().color = Color.white; // Butonu normal rengine döndürür
            }
        }
    }
    
    // Test için: Tüm ilerlemeyi sıfırlamak istersen bu fonksiyonu bir butona bağlayabilirsin
    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
    }
}