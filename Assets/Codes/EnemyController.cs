using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class EnemyController : MonoBehaviour
{
    [Header("Hedef ve Hız Ayarları")]
    public Transform player;
    public float moveSpeed = 2f;
    public float chaseDistance = 6f;
    public float attackDistance = 1.5f;
    public float attackCooldown = 1f; 
    public int attackDamage = 20;
    public float attackDelay = 0.4f; 

    [Header("Devriye (Patrol) Ayarları")]
    public float patrolSpeed = 1f;      
    public float patrolDistance = 3f;   
    
    [Header("Can Ayarları")]
    public int maxHealth = 100;
    int currentHealth;

    [Header("UI Ayarları")]
    public Image healthBarFill; 

    [Header("Ganimet Ayarları")]
    public GameObject coinPrefab; 
    public float coinDropDelay = 1f; 
    public float coinHeightOffset = -0.8f; 

    [Header("Puan Ödülleri")]
    public int meleeScoreReward = 50;      // Yakın dövüş puanı
    public int projectileScoreReward = 20; // Silah puanı
    private bool lastHitWasMelee = false;  // Son darbeyi hafızada tutmak için

    [Header("Sersemleme (Stun) Ayarları")]
    public float stunDuration = 1.2f; 

    [Header("Ses Ayarları (YENİ)")]
    public AudioClip attackSound; // Saldırı ses klibi
    public AudioClip dieSound;    // Ölme ses klibi
    private AudioSource audioSource; // Sesi çalacak olan dahili bileşen

    private Animator anim;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isStunned = false;

    private Vector2 startPos;
    private bool movingRight = true;

    private PlayerController player1Script;
    private PlayerController2 player2Script;
    private PlayerController3 player3Script; 

    void Start()
    {
        anim = GetComponent<Animator>();
        currentHealth = maxHealth; 
        
        startPos = transform.position; 

        // Dahili AudioSource bileşenini koda tanıtıyoruz
        audioSource = GetComponent<AudioSource>();

        if (player != null)
        {
            player1Script = player.GetComponent<PlayerController>();
            player2Script = player.GetComponent<PlayerController2>();
            player3Script = player.GetComponent<PlayerController3>(); 
        }
    }

    void Update()
    {
        if (isDead || isStunned || player == null) return;

        bool isPlayerDead = (player1Script != null && player1Script.isDead) || 
                            (player2Script != null && player2Script.isDead) ||
                            (player3Script != null && player3Script.isDead);
                            
        if (isPlayerDead)
        {
            anim.SetFloat("Speed", 0f); 
            return; 
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackDistance)
            Attack();
        else if (distanceToPlayer <= chaseDistance)
            Chase();
        else
            Patrol(); 
    }

    public void TakeDamage(int damage, bool isMelee)
    {
        if (isDead) return;

        lastHitWasMelee = isMelee; 
        currentHealth -= damage;

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Die(); 
        }
        else
        {
            CancelInvoke("ResetStun");
            CancelInvoke("PerformEnemyDamage");
            CancelInvoke("ResetAttack");
            
            isAttacking = false;
            isStunned = true;
            anim.SetTrigger("Hurt"); 
            Invoke("ResetStun", stunDuration); 
        }
    }

    void ResetStun()
    {
        isStunned = false;
    }

    void Die()
    {
        isDead = true;
        anim.SetBool("isDead", true);

        // --- ÖLME SESİ TETİKLENDİ ---
        if (audioSource != null && dieSound != null)
        {
            audioSource.PlayOneShot(dieSound);
        }
        
        if (healthBarFill != null)
        {
            healthBarFill.transform.parent.gameObject.SetActive(false); 
        }

        int finalScore = lastHitWasMelee ? meleeScoreReward : projectileScoreReward;

        if (player1Script != null) player1Script.AddScore(finalScore);
        if (player2Script != null) player2Script.AddScore(finalScore);
        if (player3Script != null) player3Script.AddScore(finalScore); 

        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.PuanKazan(finalScore);
        }

        Invoke("CoinDrop", coinDropDelay);

        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().gravityScale = 0;
        GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        this.enabled = false;

        Destroy(gameObject, 2f); 
    }

    void CoinDrop()
    {
        if (coinPrefab != null)
        {
            Vector3 dropPosition = new Vector3(transform.position.x, transform.position.y + coinHeightOffset, transform.position.z);
            Instantiate(coinPrefab, dropPosition, Quaternion.identity);
        }
    }

    void Patrol()
    {
        if (isAttacking) return;
        anim.SetFloat("Speed", 1f); 
        if (movingRight)
        {
            transform.localScale = new Vector3(1, 1, 1);
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(startPos.x + patrolDistance, transform.position.y), patrolSpeed * Time.deltaTime);
            if (transform.position.x >= startPos.x + patrolDistance) movingRight = false;
        }
        else
        {
            transform.localScale = new Vector3(-1, 1, 1);
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(startPos.x - patrolDistance, transform.position.y), patrolSpeed * Time.deltaTime);
            if (transform.position.x <= startPos.x - patrolDistance) movingRight = true;
        }
    }

    void Chase()
    {
        if (isAttacking) return;
        anim.SetFloat("Speed", 1f);
        if (player.position.x > transform.position.x) transform.localScale = new Vector3(1, 1, 1);
        else if (player.position.x < transform.position.x) transform.localScale = new Vector3(-1, 1, 1);
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(player.position.x, transform.position.y), moveSpeed * Time.deltaTime);
    }

    void Attack()
    {
        anim.SetFloat("Speed", 0f);
        if (!isAttacking)
        {
            isAttacking = true;
            anim.SetTrigger("Attack");

            // --- SALDIRI SESİ TETİKLENDİ ---
            if (audioSource != null && attackSound != null)
            {
                audioSource.PlayOneShot(attackSound);
            }

            Invoke("PerformEnemyDamage", attackDelay);
            Invoke("ResetAttack", attackCooldown);
        }
    }

    void PerformEnemyDamage()
    {
        if (isDead || isStunned) return;

        if (Vector2.Distance(transform.position, player.position) <= attackDistance)
        {
            if (player1Script != null && !player1Script.isDead) player1Script.TakeDamage(attackDamage);
            if (player2Script != null && !player2Script.isDead) player2Script.TakeDamage(attackDamage);
            if (player3Script != null && !player3Script.isDead) player3Script.TakeDamage(attackDamage); 
        }
    }

    void ResetAttack()
    {
        if (isDead) return; // Koruma kalkanı
        isAttacking = false;
    }
}