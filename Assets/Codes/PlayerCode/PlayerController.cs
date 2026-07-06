using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMP_Text = TMPro.TMP_Text; 

public class PlayerController : MonoBehaviour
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

    [Header("Saldırı Ayarları")]
    public Transform attackPoint;      
    public float attackRange = 0.5f;   
    public LayerMask enemyLayers;      
    public int attackDamage = 40;   
    public float meleeCooldown = 0.6f; 
    public float damageDelay = 0.2f;   
    private float nextMeleeTime = 0f;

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

    [Header("Ses Ayarları (NİHAİ)")]
    public AudioClip hurtSound;      
    public AudioClip dieSound;       
    public AudioClip walkStepSound;  
    public AudioClip runStepSound;   
    [Range(0.1f, 1f)] public float walkStepRate = 0.4f; 
    [Range(0.1f, 1f)] public float runStepRate = 0.28f; 
    private AudioSource audioSource;
    private float stepTimer = 0f;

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
        if(healthBar != null) healthBar.value = currentHealth;

        if (coinText != null) coinText.text = coinCount.ToString();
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
            // Zıpladığı an ayak sesini anında kes
            if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
        }

        if (Time.time >= nextMeleeTime)
        {
            if (Input.GetMouseButtonDown(0)) 
            { 
                nextMeleeTime = Time.time + meleeCooldown;
                anim.SetTrigger("Attack1"); 
                Invoke("PerformMeleeAttack", damageDelay); 
            }
            else if (Input.GetMouseButtonDown(1)) 
            { 
                nextMeleeTime = Time.time + meleeCooldown;
                anim.SetTrigger("Attack2"); 
                Invoke("PerformMeleeAttack", damageDelay); 
            }
            else if (Input.GetKeyDown(KeyCode.V)) 
            { 
                nextMeleeTime = Time.time + meleeCooldown;
                anim.SetTrigger("Attack3"); 
                Invoke("PerformMeleeAttack", damageDelay); 
            }
        }

        anim.SetFloat("Speed", Mathf.Abs(moveInput * currentSpeed));
        anim.SetBool("isJumping", !isGrounded);

        if (moveInput < 0 && facingRight) Flip();
        else if (moveInput > 0 && !facingRight) Flip();

        // Üst üste binmeyi engelleyen güncel ayak sesi yönetimi
        HandleFootsteps();
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
    }

    void HandleFootsteps()
    {
        // Karakter yerde sabitse ve yatayda hareket ediyorsa
        if (isGrounded && Mathf.Abs(moveInput) > 0.1f)
        {
            stepTimer += Time.deltaTime;
            
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentRate = isRunning ? runStepRate : walkStepRate;
            AudioClip currentClip = isRunning ? runStepSound : walkStepSound;

            // Zamanlayıcı dolduğunda ve şu an hiçbir ses çalmıyorsa sesi tetikle
            if (stepTimer >= currentRate)
            {
                if (audioSource != null && currentClip != null && !audioSource.isPlaying)
                {
                    audioSource.clip = currentClip; // Klibi doğrudan atıyoruz ki isPlaying doğru çalışsın
                    audioSource.Play();
                }
                stepTimer = 0f; 
            }
        }
        else
        {
            stepTimer = 0f; 
            // Durunca veya havaya sıçrayınca sadece ayak seslerini kes, hasar sesine dokunma
            if (audioSource != null && audioSource.isPlaying)
            {
                if (audioSource.clip == walkStepSound || audioSource.clip == runStepSound)
                {
                    audioSource.Stop();
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if(healthBar != null) healthBar.value = currentHealth; 

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Hasar alırken mevcut ayak sesini kesip hasar sesini öncelikli çalıyoruz
            if (audioSource != null && hurtSound != null)
            {
                audioSource.clip = hurtSound;
                audioSource.Play();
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
            audioSource.clip = dieSound;
            audioSource.Play();
        }

        this.enabled = false; 

        Invoke("CallGameOver", 1.5f);
        Destroy(gameObject, 2f); 
    }

    void CallGameOver()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.ShowGameOver();
        }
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
            if (normalEnemy != null)
            {
                normalEnemy.TakeDamage(attackDamage, true);
                continue;
            }

            BossLevel1Controller boss1 = enemy.GetComponent<BossLevel1Controller>();
            if (boss1 != null)
            {
                boss1.TakeDamage(attackDamage);
                continue;
            }

            BossLevel2Controller boss2 = enemy.GetComponent<BossLevel2Controller>();
            if (boss2 != null)
            {
                boss2.TakeDamage(attackDamage);
                continue;
            }

            BossLevel3Controller boss3 = enemy.GetComponent<BossLevel3Controller>();
            if (boss3 != null)
            {
                boss3.TakeDamage(attackDamage);
                continue;
            }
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