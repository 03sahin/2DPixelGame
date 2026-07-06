using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossLevel3Controller : MonoBehaviour
{
    [Header("Hedef Ayarları")]
    public Transform player;
    public float moveSpeed = 1.5f;

    [Header("2 Katlı Menzil Ayarları")]
    public float shockwaveAttackDistance = 8f; 
    public float meleeChaseDistance = 4f; 
    public float meleeAttackDistance = 2f; 

    [Header("Saldırı Bekleme Süreleri ve Hasarlar")]
    public float meleeCooldown = 1.5f;
    public int meleeDamage = 25;
    public float meleeAttackDelay = 0.3f;

    public float shockwaveCooldown = 4f;
    public int shockwaveDamage = 35;
    public float shockwaveAttackDelay = 0.6f;

    [Header("Can Ayarları")]
    public int maxHealth = 500;
    private int currentHealth;

    [Header("UI Ayarları")]
    public Image healthBarFill;

    [Header("Ses Ayarları (YENİ)")]
    public AudioClip meleeAttackSound;  // Yakın mesafe saldırı sesi
    public AudioClip headButtSound;     // Kafa yere vurma (Şok dalgası) sesi
    public AudioClip dieSound;          // Ölme sesi
    private AudioSource audioSource;

    private Animator anim;
    private Rigidbody2D rb;
    private bool isAttacking = false;
    private bool isDead = false;
    private float nextMeleeTime = 0f;
    private float nextShockwaveTime = 0f;

    private PlayerController player1Script;
    private PlayerController2 player2Script;
    private PlayerController3 player3Script;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>(); 
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;

        if (player != null)
        {
            player1Script = player.GetComponent<PlayerController>();
            player2Script = player.GetComponent<PlayerController2>();
            player3Script = player.GetComponent<PlayerController3>();
        }
    }

    void Update()
    {
        if (isDead || player == null) return;

        bool isPlayerDead = (player1Script != null && player1Script.isDead) || 
                            (player2Script != null && player2Script.isDead) ||
                            (player3Script != null && player3Script.isDead);
        if (isPlayerDead)
        {
            anim.SetFloat("Speed", 0f);
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (!isAttacking)
        {
            if (player.position.x > transform.position.x) transform.localScale = new Vector3(-1, 1, 1);
            else if (player.position.x < transform.position.x) transform.localScale = new Vector3(1, 1, 1);
        }
        
        if (distanceToPlayer <= meleeAttackDistance && Time.time >= nextMeleeTime && !isAttacking)
        {
            StartCoroutine(PerformMeleeAttack());
        }
        else if (distanceToPlayer <= meleeChaseDistance && !isAttacking)
        {
            ChasePlayer();
        }
        else if (distanceToPlayer <= shockwaveAttackDistance && Time.time >= nextShockwaveTime && !isAttacking)
        {
            anim.SetFloat("Speed", 0f);
            rb.velocity = new Vector2(0, rb.velocity.y);
            StartCoroutine(PerformShockwaveAttack());
        }
        else if (!isAttacking)
        {
            anim.SetFloat("Speed", 0f);
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
    }

    void ChasePlayer()
    {
        anim.SetFloat("Speed", 1f);
        float direction = player.position.x > transform.position.x ? 1 : -1;
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
    }

    IEnumerator PerformMeleeAttack()
    {
        isAttacking = true;
        anim.SetFloat("Speed", 0f);
        rb.velocity = new Vector2(0, rb.velocity.y);
        
        anim.SetTrigger("MeleeAttack");
        nextMeleeTime = Time.time + meleeCooldown;

        // --- YAKIN SALDIRI SESİ ---
        if (audioSource != null && meleeAttackSound != null)
        {
            audioSource.PlayOneShot(meleeAttackSound);
        }

        yield return new WaitForSeconds(meleeAttackDelay);

        if (Vector2.Distance(transform.position, player.position) <= meleeAttackDistance && !isDead)
        {
            ApplyDamageToPlayer(meleeDamage);
        }

        isAttacking = false;
    }

    IEnumerator PerformShockwaveAttack()
    {
        isAttacking = true;
        anim.SetFloat("Speed", 0f);
        rb.velocity = new Vector2(0, rb.velocity.y);

        anim.SetTrigger("HeadButtAttack");
        nextShockwaveTime = Time.time + shockwaveCooldown;

        // --- KAFA YERE VURMA SESİ ---
        if (audioSource != null && headButtSound != null)
        {
            audioSource.PlayOneShot(headButtSound);
        }

        yield return new WaitForSeconds(shockwaveAttackDelay);

        if (!isDead)
        {
            bool isPlayerGrounded = true;

            if (player3Script != null) isPlayerGrounded = !player3Script.isDead && (player3Script.GetComponent<Animator>().GetBool("isJumping") == false);
            else if (player2Script != null) isPlayerGrounded = !player2Script.isDead && (player2Script.GetComponent<Animator>().GetBool("isJumping") == false);
            else if (player1Script != null) isPlayerGrounded = !player1Script.isDead && (player1Script.GetComponent<Animator>().GetBool("isJumping") == false);

            if (isPlayerGrounded)
            {
                ApplyDamageToPlayer(shockwaveDamage);
                Debug.Log("<color=red>Boss Uzaktan Yere Kafa Attı! Şok Dalgası Hasarı!</color>");
            }
        }

        isAttacking = false;
    }

    void ApplyDamageToPlayer(int damage)
    {
        if (player1Script != null && !player1Script.isDead) player1Script.TakeDamage(damage);
        if (player2Script != null && !player2Script.isDead) player2Script.TakeDamage(damage);
        if (player3Script != null && !player3Script.isDead) player3Script.TakeDamage(damage);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (healthBarFill != null) healthBarFill.fillAmount = (float)currentHealth / maxHealth;

        if (currentHealth <= 0) Die();
        else anim.SetTrigger("Hurt"); 
    }

    void Die()
    {
        isDead = true;
        anim.SetBool("isDead", true);
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        // --- ÖLME SESİ ---
        if (dieSound != null)
        {
            AudioSource.PlayClipAtPoint(dieSound, transform.position);
        }
        
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.PuanKazan(500);
            levelManager.Invoke("ShowVictory", 2f);
        }

        CustomArenaManager arenaManager = FindObjectOfType<CustomArenaManager>();
        if (arenaManager != null) arenaManager.BossOldu();

        Destroy(gameObject, 3f);
    }
}