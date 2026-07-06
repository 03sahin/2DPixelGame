using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class LevelManager : MonoBehaviour
{
    [Header("Arayüz Panelleri")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Oyuncu Bilgileri")]
    public TextMeshProUGUI playerNameText; 

    [Header("Altın Sistemi")]
    public int mevcutAltin = 0; 
    public TextMeshProUGUI hudAltinText; 
    public TextMeshProUGUI victoryGoldText; 

    [Header("Puan Sistemi")] 
    public int mevcutPuan = 0;
    public TextMeshProUGUI hudPuanText; 

    void Start()
    {
        string savedName = PlayerPrefs.GetString("PlayerNickname", "Oyuncu");

        if (playerNameText != null) playerNameText.text = savedName;
        if (hudAltinText != null) hudAltinText.text = "0";
        if (hudPuanText != null) hudPuanText.text = "0"; 
    }

    public void AltinTopla(int miktar)
    {
        mevcutAltin += miktar;
        if (hudAltinText != null) hudAltinText.text = mevcutAltin.ToString();
    }

    public void PuanKazan(int miktar)
    {
        mevcutPuan += miktar;
        if (hudPuanText != null) hudPuanText.text = mevcutPuan.ToString();
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void ShowVictory()
    {
        victoryPanel.SetActive(true);

        if (victoryGoldText != null)
        {
            victoryGoldText.text = "Bu Bolumde Toplanan: " + mevcutAltin.ToString() + " Altın";
        }

        string savedName = PlayerPrefs.GetString("PlayerNickname", "Oyuncu");
        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1; 

        if (DatabaseManager.instance != null)
        {
            DatabaseManager.instance.OyuncuVerisiniGuncelle(savedName, nextLevel, mevcutAltin, mevcutPuan);
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // --- BU FONKSİYON GÜNCELLENDİ ---
    public void GoToMainMenu()
    {
        // Menüye dönerken direkt Level Seçme ekranına ışınlanma iznini aktif tutuyoruz
        PlayerPrefs.SetInt("DirectToLevelSelect", 1);
        PlayerPrefs.Save();
        
        SceneManager.LoadScene(0); // Ana menü sahnesini yükle
    }

    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }
}