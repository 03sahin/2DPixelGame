using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;

    [Header("Giriş/Kayıt Giriş Kutuları")]
    public TMP_InputField usernameInput; 
    public TMP_InputField passwordInput; 

    [Header("UI Bildirim Ayarı")]
    public TextMeshProUGUI infoText; 

    [Header("Level Butonları")] 
    public Button[] levelButtons; 

    private void Start()
    {
        if (infoText != null) infoText.text = "";

        // --- İSTEDİĞİN ÖZELLİK: OYUNDAN MI DÖNDÜK KONTROLÜ ---
        // Eğer bu değer 1 ise, oyuncu zaten giriş yapmış ve bir bölümden geri dönmüştür.
        if (PlayerPrefs.GetInt("DirectToLevelSelect", 0) == 1)
        {
            ButonKilitleriniAyarla();
            mainMenuPanel.SetActive(false); // Giriş ekranını gizle
            levelSelectPanel.SetActive(true); // Direkt bölüm seçmeyi aç
        }
    }

    // 1. "GİRİŞ" BUTONUNA BAĞLA
    public void GirisYapButonu()
    {
        string playerName = usernameInput.text;
        string playerPassword = passwordInput.text;

        if (string.IsNullOrEmpty(playerName) || playerName.Trim() == "" || string.IsNullOrEmpty(playerPassword))
        {
            MesajGoster("Lutfen kullanici adi ve sifre girin!");
            return; 
        }

        int sonuc = DatabaseManager.instance.OyuncuGirisYap(playerName, playerPassword);

        if (sonuc == 1) 
        {
            PlayerPrefs.SetString("PlayerNickname", playerName);
            // Giriş başarılı olduğu için artık menüye dönerse direkt buraya gelebilir
            PlayerPrefs.SetInt("DirectToLevelSelect", 1); 
            PlayerPrefs.Save();

            ButonKilitleriniAyarla();
            mainMenuPanel.SetActive(false);
            levelSelectPanel.SetActive(true);
        }
        else if (sonuc == 0)
        {
            MesajGoster("Giris Basarisiz: Sifre Hatali!");
        }
        else
        {
            MesajGoster("Kullanici Bulunamadi! Once Kayit Olun.");
        }
    }

    // 2. "KAYIT OL" BUTONUNA BAĞLA
    public void KayitOlButonu()
    {
        string playerName = usernameInput.text;
        string playerPassword = passwordInput.text;

        if (string.IsNullOrEmpty(playerName) || playerName.Trim() == "" || string.IsNullOrEmpty(playerPassword))
        {
            MesajGoster("Kayit icin kullanici adı ve sifre gerekli!");
            return; 
        }

        bool kayitDurumu = DatabaseManager.instance.OyuncuKayitOl(playerName, playerPassword);

        if (kayitDurumu)
        {
            PlayerPrefs.SetString("PlayerNickname", playerName);
            // Kayıt sonrası da direkt buraya yönlendirilmeyi açıyoruz
            PlayerPrefs.SetInt("DirectToLevelSelect", 1);
            PlayerPrefs.Save();

            Debug.Log("<color=yellow>Yeni Hesap Başarıyla Oluşturuldu!</color>");
            ButonKilitleriniAyarla();
            mainMenuPanel.SetActive(false);
            levelSelectPanel.SetActive(true);
        }
        else
        {
            MesajGoster("Kullanıcı mevcut!");
        }
    }

    public void MesajGoster(string mesaj)
    {
        if (infoText != null)
        {
            StopAllCoroutines();
            StartCoroutine(MesajSureci(mesaj));
        }
    }

    private IEnumerator MesajSureci(string mesaj)
    {
        infoText.text = mesaj; 
        yield return new WaitForSeconds(2f); 
        infoText.text = ""; 
    }

    private void ButonKilitleriniAyarla()
    {
        int ulasilanLevel = PlayerPrefs.GetInt("UlasilanLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i + 1 > ulasilanLevel)
            {
                levelButtons[i].interactable = false; 
            }
            else
            {
                levelButtons[i].interactable = true;  
            }
        }
    }

    public void CloseLevelSelect()
    {
        // Oyuncu level select panelindeki "Geri/Kapat" butonuna basarsa tamamen çıkış yapmış sayabiliriz
        // İstersen bu satırı kaldırabilirsin, ama en başa dönmek isterse diye sıfırlıyoruz.
        PlayerPrefs.SetInt("DirectToLevelSelect", 0);
        PlayerPrefs.Save();

        levelSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        if (infoText != null) infoText.text = ""; 
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    public void PlayLevel4()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Level4"); 
    }

    public void QuitGame()
    {
        // Oyundan tamamen çıkarken de sıfırlayalım ki sonraki gün ilk açışta şifre sorsun
        PlayerPrefs.SetInt("DirectToLevelSelect", 0);
        PlayerPrefs.Save();
        Application.Quit();
        Debug.Log("Oyundan Çıkıldı!");
    }
}