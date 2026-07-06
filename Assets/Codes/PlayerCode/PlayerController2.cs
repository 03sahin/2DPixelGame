using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class PlayerController2 : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float walkSpeed = 4f;   
    public float runSpeed = 7f;    
    public float jumpForce = 10f;  

    [Header("Yer Kontrol Ayarları")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask whatIsGround;
    private bool isGrounded;

    [Header("Yakın Saldırı (Kombo) Ayarları")]
    public Transform attackPoint;      
    public float attackRange = 0.5f;   
    public LayerMask enemyLayers;      
    public int attackDamage = 40;  
    public float attackRate = 0.4f;      
    public float comboResetTime = 1.0f;  
    public float damageDelay = 0.2f;   
    
    private float nextMeleeTime = 0f;
    private float lastClickTime = 0f;    
    private int comboStep = 0;           

    [Header("Uzak Saldırı Ayarları - Mouse1")]
    public GameObject projectilePrefab; 
    public Transform firePoint;         
    public float fireRate = 0.8f;       
    public float spreadAngle = 15f;     
    private float nextFireTime = 0f;

    [Header("Mermi Ayarları")]
    public int maxAmmo = 5;         
    public int currentAmmo;         
    public int reserveAmmo = 5;     
    public float reloadTime = 1.5f; 
    private bool isReloading = false; 
    public TMP_Text ammoText;       

    [Header("Can Ayarları")]
    public int maxHealth = 100;
    private int currentHealth;
    public Slider healthBar; 
    public bool isDead = false;

    [Header("Coin Ayarları")]
    public int coinCount = 0;
    public TMP_Text coinText; 

    [Header("Puan Ayarları")]
    public int scoreCount = 0;
    public TMP_Text scoreText; 

    [Header("Ses Ayarları (DÖNGÜSEL NİHAİ SÜRÜM)")]
    public AudioClip hurtSound;      
    public AudioClip dieSound;       
    public AudioClip walkStepSound;  
    public AudioClip runStepSound;   
    public AudioClip shootSound;     
    public AudioClip reloadSound;    

    private AudioSource audioSource;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    private float currentSpeed;
    private bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;
        if(healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (coinText != null) coinText.text = coinCount.ToString();
        currentAmmo = maxAmmo;
        UpdateAmmoUI();

        if (scoreText != null) scoreText.text = "Puan: " + scoreCount.ToString();
    }

    void Update()
    {
        if (isDead) return; 

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.LeftShift)) currentSpeed = runSpeed; 
        else currentSpeed = walkSpeed; 

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = Vector2.up * jumpForce;
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo && reserveAmmo > 0 && !isReloading)
        {
            StartCoroutine(ReloadRoutine());
        }

        if (Time.time - lastClickTime > comboResetTime)
        {
            comboStep = 0;
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nextMeleeTime && !isReloading) 
        { 
            lastClickTime = Time.time;                  
            nextMeleeTime = Time.time + attackRate;     
            comboStep++;                                

            if (comboStep == 1)
            {
                anim.SetTrigger("Attack1"); 
                Invoke("PerformMeleeAttack", damageDelay); 
            }
            else if (comboStep >= 2)
            {
                anim.SetTrigger("Attack1"); 
                Invoke("PerformMeleeAttack", damageDelay); 
                comboStep = 0; 
            }
        }
        
        if (Input.GetMouseButtonDown(1) && Time.time >= nextFireTime && !isReloading)
        {
            if (currentAmmo > 0)
            {
                nextFireTime = Time.time + fireRate; 
                
                if (audioSource != null && shootSound != null)
                {
                    audioSource.PlayOneShot(shootSound, 1f);
                }

                anim.SetTrigger("Shot");
                Shoot();
                currentAmmo--; 
                UpdateAmmoUI();

                if (currentAmmo <= 0 && reserveAmmo > 0)
                {
                    StartCoroutine(ReloadRoutine());
                }
            }
        }

        anim.SetFloat("Speed", Mathf.Abs(moveInput * currentSpeed));
        anim.SetBool("isJumping", !isGrounded);

        if (moveInput < 0 && facingRight) Flip();
        else if (moveInput > 0 && !facingRight) Flip();

        // Döngüsel ayak sesi yönetimi
        HandleFootsteps();
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
    }

    // --- KESİNTİSİZ DÖNGÜSEL SES SİSTEMİ ---
    void HandleFootsteps()
    {
        // Karakter yerdeyse ve hareket ediyorsa
        if (isGrounded && Mathf.Abs(moveInput) > 0.1f)
        {
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            AudioClip targetClip = isRunning ? runStepSound : walkStepSound;

            if (audioSource != null && targetClip != null)
            {
                // Eğer zaten doğru ses klibi dönerek çalıyorsa hiçbir şey yapma, devam etsin
                if (audioSource.clip == targetClip && audioSource.isPlaying)
                {
                    return;
                }

                // Eğer yürümeden koşmaya veya tam tersine geçtiyse klibi güncelle
                audioSource.clip = targetClip;
                audioSource.loop = true; // SES BİTİNCE OTOMATİK BAŞA DÖNSÜN
                audioSource.volume = 0.6f; // Silahı bastırmasın diye hafif kısık
                audioSource.Play();
            }
        }
        else
        {
            // Karakter durduysa veya havaya zıpladıysa döngüyü anında kapat ve sesi kes
            if (audioSource != null && audioSource.isPlaying)
            {
                // Sadece ayak seslerini kesiyoruz, hasar veya silah seslerini ellememek için kontrol koyduk
                if (audioSource.clip == walkStepSound || audioSource.clip == runStepSound)
                {
                    audioSource.loop = false;
                    audioSource.Stop();
                    audioSource.clip = null; // Kutuyu temizle
                }
            }
        }
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;
        UpdateAmmoUI();
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;
        anim.SetTrigger("Reload"); 

        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound, 1f);
        }

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = maxAmmo - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        UpdateAmmoUI();
        isReloading = false;
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null) ammoText.text = currentAmmo + "/" + reserveAmmo;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if(healthBar != null) healthBar.value = currentHealth; 

        if (currentHealth <= 0) Die();
        else
        {
            if (audioSource != null && hurtSound != null)
            {
                audioSource.PlayOneShot(hurtSound);
            }
            anim.SetTrigger("Hurt"); 
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        if (healthBar != null) healthBar.value = currentHealth;
    }

    void Die()
    {
        isDead = true;
        anim.SetBool("isDead", true);
        rb.velocity = Vector2.zero; 

        if (audioSource != null && dieSound != null)
        {
            audioSource.PlayOneShot(dieSound);
        }

        this.enabled = false; 
        Invoke("CallGameOver", 1.5f);
        Destroy(gameObject, 2f); 
    }

    void CallGameOver()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null) levelManager.ShowGameOver();
        else 
        {
            CustomArenaManager arenaManager = FindObjectOfType<CustomArenaManager>();
            if (arenaManager != null) arenaManager.OyuncuOldu();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void PerformMeleeAttack()
    {
        if (isDead) return; 
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach(Collider2D enemy in hitEnemies)
        {
            EnemyController normalEnemy = enemy.GetComponent<EnemyController>();
            if (normalEnemy != null) { normalEnemy.TakeDamage(attackDamage, true); continue; }

            BossLevel1Controller boss1 = enemy.GetComponent<BossLevel1Controller>();
            if (boss1 != null) { boss1.TakeDamage(attackDamage); continue; }

            BossLevel2Controller boss2 = enemy.GetComponent<BossLevel2Controller>();
            if (boss2 != null) { boss2.TakeDamage(attackDamage); continue; }

            BossLevel3Controller boss3 = enemy.GetComponent<BossLevel3Controller>();
            if (boss3 != null) { boss3.TakeDamage(attackDamage); continue; }
        }
    }
    
    void Shoot()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            Quaternion bulletBaseRotation = facingRight ? Quaternion.identity : Quaternion.Euler(0, 0, 180f);
            Instantiate(projectilePrefab, firePoint.position, bulletBaseRotation);

            Quaternion rotUp = bulletBaseRotation * Quaternion.Euler(0, 0, spreadAngle);
            Instantiate(projectilePrefab, firePoint.position, rotUp);

            Quaternion rotDown = bulletBaseRotation * Quaternion.Euler(0, 0, -spreadAngle);
            Instantiate(projectilePrefab, firePoint.position, rotDown);
        }
    }

    public void AddCoin()
    {
        coinCount++; 
        if (coinText != null) coinText.text = coinCount.ToString(); 
    }

    public void AddScore(int amount)
    {
        scoreCount += amount; 
        if (scoreText != null) scoreText.text = "Puan: " + scoreCount.ToString(); 
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}