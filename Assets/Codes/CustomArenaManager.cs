using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomArenaManager : MonoBehaviour
{
    [Header("Karakter Prefableri")]
    public GameObject[] playerPrefabs; // Sırasıyla Player1, Player2, Player3

    [Header("Boss Prefableri")]
    public GameObject[] bossPrefabs; // Sırasıyla Boss1, Boss2, Boss3

    [Header("Doğma Noktaları")]
    public Transform playerSpawnPoint;
    public Transform bossSpawnPoint;

    [Header("SelectionCanvas Altındaki Ana Paneller")]
    public GameObject selectionPanel;      // Karakter/Boss seçtiğin ilk panel
    public GameObject player1UIPanel;      // Player 1 için hazırladığın arayüz paneli
    public GameObject player2And3UIPanel;  // Player 2 ve 3 için hazırladığın arayüz paneli
    public GameObject bossHealthBarCanvas;  // Boss'un büyük can barı paneli

    [Header("Player 1 Arayüz Elemanları")]
    public Slider player1HealthBar;
    public TMPro.TMP_Text player1NameText;  // Buraya Şahin ismi yazılacak
    public TMPro.TMP_Text player1ScoreText; 

    [Header("Player 2-3 Arayüz Elemanları")]
    public Slider player2And3HealthBar;
    public TMPro.TMP_Text player2And3NameText; // Buraya Şahin ismi yazılacak
    public TMPro.TMP_Text player2And3ScoreText; 
    public TMPro.TMP_Text player2And3AmmoText;  

    [Header("Kazanma / Kaybetme Panelleri (ORTAK)")]
    public GameObject activeGameOverPanel; // Ortak GameOverPanel
    public GameObject activeVictoryPanel;  // Ortak VictoryPanel

    [Header("Kamera Ayarı")]
    public GameObject mainCameraObj; 

    // STATIC DEĞİŞKENLER: Sahne yeniden yüklense bile seçilen karakter ve boss hafızada kalır!
    private static int selectedPlayerIndex = -1;
    private static int selectedBossIndex = -1;

    private void Start()
    {
        // --- 1. ADIM: BUTONLARA PİKSEL HASSASİYETİ (ALPHA HIT TEST) ENJEKTE ETME ---
        SetButtonAlphaThreshold("Btn_Player1");
        SetButtonAlphaThreshold("Btn_Player2");
        SetButtonAlphaThreshold("Btn_Player3");
        SetButtonAlphaThreshold("Btn_Boss1");
        SetButtonAlphaThreshold("Btn_Boss2");
        SetButtonAlphaThreshold("Btn_Boss3");

        // --- 2. ADIM: RÖVANŞ SİSTEMİ KONTROLÜ ---
        if (selectedPlayerIndex != -1 && selectedBossIndex != -1)
        {
            if (selectionPanel != null) selectionPanel.SetActive(false);
            StartBattleDirectly();
        }
        else
        {
            if (selectionPanel != null) selectionPanel.SetActive(true);
            if (player1UIPanel != null) player1UIPanel.SetActive(false);
            if (player2And3UIPanel != null) player2And3UIPanel.SetActive(false);
            if (bossHealthBarCanvas != null) bossHealthBarCanvas.SetActive(false);
        }
    }

    // GÜVENLİ HASSASİYET FONKSİYONU: Read/Write kapalı olsa bile oyunun çökmesini engeller.
    private void SetButtonAlphaThreshold(string buttonName)
    {
        GameObject btnObj = GameObject.Find(buttonName);
        if (btnObj != null)
        {
            Image btnImage = btnObj.GetComponent<Image>();
            if (btnImage != null && btnImage.sprite != null)
            {
                try
                {
                    // 0.1f değeri, %10'dan daha fazla şeffaf olan boş pikselleri tıklamaya kapatır
                    btnImage.alphaHitTestMinimumThreshold = 0.1f;
                }
                catch (System.InvalidOperationException)
                {
                    // Eğer görselin Read/Write tiki kaldırıldıysa, Unity'nin çökmesini engeller
                    // Sadece konsola küçük bir uyarı bırakır ve buton normal kutu modunda çalışmaya devam eder.
                    Debug.LogWarning($"[Sistem Uyarısı] '{buttonName}' butonunun görselinde Read/Write kapalı. Bu buton standart kutu hassasiyetiyle çalışacak.");
                }
            }
        }
    }

    public void SelectPlayer(int index)
    {
        selectedPlayerIndex = index;
    }

    public void SelectBoss(int index)
    {
        selectedBossIndex = index;
    }

    public void StartBattle()
    {
        if (selectedPlayerIndex != -1 && selectedBossIndex != -1)
        {
            StartBattleDirectly();
        }
    }

    private void StartBattleDirectly()
    {
        if (selectionPanel != null) selectionPanel.SetActive(false);
        if (bossHealthBarCanvas != null) bossHealthBarCanvas.SetActive(true);

        // HAFIZADAN NICKNAME OKUMA (MenuManager'ın kaydettiği ismi çeker)
        string saklananIsim = PlayerPrefs.GetString("PlayerNickname", "PLAYER");

        if (selectedPlayerIndex == 0) 
        {
            if (player1UIPanel != null) player1UIPanel.SetActive(true);
            if (player2And3UIPanel != null) player2And3UIPanel.SetActive(false);
        }
        else 
        {
            if (player1UIPanel != null) player1UIPanel.SetActive(false);
            if (player2And3UIPanel != null) player2And3UIPanel.SetActive(true);
        }

        if (activeGameOverPanel != null) activeGameOverPanel.SetActive(false);
        if (activeVictoryPanel != null) activeVictoryPanel.SetActive(false);

        GameObject spawnedPlayer = Instantiate(playerPrefabs[selectedPlayerIndex], playerSpawnPoint.position, Quaternion.identity);
        GameObject spawnedBoss = Instantiate(bossPrefabs[selectedBossIndex], bossSpawnPoint.position, Quaternion.identity);

        // UI Enjeksiyonları ve Nickname Basımı
        if (selectedPlayerIndex == 0)
        {
            PlayerController p1 = spawnedPlayer.GetComponent<PlayerController>();
            if (p1 != null) 
            { 
                p1.healthBar = player1HealthBar; 
                p1.scoreText = player1ScoreText;
                if(player1HealthBar != null) { player1HealthBar.maxValue = p1.maxHealth; player1HealthBar.value = p1.maxHealth; }
                
                // İsmi Text alanına yazdırıyoruz
                if (player1NameText != null) player1NameText.text = saklananIsim.ToUpper(); 
                if (player1ScoreText != null) p1.scoreText.text = "Puan: " + p1.scoreCount.ToString();
            }
        }
        else if (selectedPlayerIndex == 1)
        {
            PlayerController2 p2 = spawnedPlayer.GetComponent<PlayerController2>();
            if (p2 != null) 
            { 
                p2.healthBar = player2And3HealthBar; 
                p2.scoreText = player2And3ScoreText; 
                p2.ammoText = player2And3AmmoText;
                if(player2And3HealthBar != null) { player2And3HealthBar.maxValue = p2.maxHealth; player2And3HealthBar.value = p2.maxHealth; }
                
                if (player2And3NameText != null) player2And3NameText.text = saklananIsim.ToUpper();
                if (player2And3ScoreText != null) p2.scoreText.text = "Puan: " + p2.scoreCount.ToString();
            }
        }
        else if (selectedPlayerIndex == 2)
        {
            PlayerController3 p3 = spawnedPlayer.GetComponent<PlayerController3>();
            if (p3 != null) 
            { 
                p3.healthBar = player2And3HealthBar; 
                p3.scoreText = player2And3ScoreText; 
                p3.ammoText = player2And3AmmoText;
                if(player2And3HealthBar != null) { player2And3HealthBar.maxValue = p3.maxHealth; player2And3HealthBar.value = p3.maxHealth; }
                
                if (player2And3NameText != null) player2And3NameText.text = saklananIsim.ToUpper();
                if (player2And3ScoreText != null) p3.scoreText.text = "Puan: " + p3.scoreCount.ToString();
            }
        }

        LinkBossToPlayer(spawnedBoss, spawnedPlayer.transform);
        AssignPlayerToCamera(spawnedPlayer.transform);
    }

    public void OyuncuOldu()
    {
        if (activeGameOverPanel != null) activeGameOverPanel.SetActive(true);
    }

    public void BossOldu()
    {
        Invoke("ShowVictoryPanelDelayed", 1.5f);
    }

    private void ShowVictoryPanelDelayed()
    {
        if (activeVictoryPanel != null) activeVictoryPanel.SetActive(true);
    }

    void LinkBossToPlayer(GameObject bossObj, Transform playerTransform)
    {
        if (bossObj.GetComponent<BossLevel1Controller>() != null) bossObj.GetComponent<BossLevel1Controller>().player = playerTransform;
        else if (bossObj.GetComponent<BossLevel2Controller>() != null) bossObj.GetComponent<BossLevel2Controller>().player = playerTransform;
        else if (bossObj.GetComponent<BossLevel3Controller>() != null) bossObj.GetComponent<BossLevel3Controller>().player = playerTransform;
    }

    void AssignPlayerToCamera(Transform playerTransform)
    {
        if (mainCameraObj == null) return;
    }

    // --- OYUN SONU BUTON FONKSİYONLARI ---

    public void RestartLevel()
    {
        Time.timeScale = 1f; 
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        selectedPlayerIndex = -1;
        selectedBossIndex = -1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); 
    }
}