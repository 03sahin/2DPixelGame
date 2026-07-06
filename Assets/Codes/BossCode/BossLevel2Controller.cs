using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossLevel2Controller : MonoBehaviour
{
    [Header("Mesafe Ayarları")]
    public Transform player;
    public float moveSpeed = 3f;
    public float chaseDistance = 20f;
    public float rangedAttackDistance = 10f;
    public float meleeAttackDistance = 2.5f;

    [Header("Yakın Saldırı (Melee)")]
    public int meleeDamage = 35;
    public float meleeCooldown = 1.2f;
    private float nextMeleeTime = 0f;

    [Header("Uzak Saldırı (Ranged)")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float rangedCooldown = 2.5f;
    private float nextRangedTime = 0f;

    [Header("Can Ayarları")]
    public int maxHealth = 500;
    private int currentHealth;
    public Image healthBarFill;
    public int bossScoreReward = 1500;

    [Header("Ses Ayarları (SADECE BELİRTİLENLER)")]
    public AudioClip meleeAttackSound;  // Yakın mesafe ses klibi
    public AudioClip rangedAttackSound; // Uzak mesafe ses klibi
    public AudioClip dieSound;          // Ölme ses klibi
    private AudioSource audioSource;

    private Animator anim;
    private Rigidbody2D rb;
    private Collider2D bossCollider;
    private bool isDead = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        InvokeRepeating("FindPlayer", 0f, 1f); 
    }

    void FindPlayer()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (isDead || player == null) return;

        float distance = Vector2.Distance(bossCollider.bounds.ClosestPoint(player.position), player.position);
        float dir = player.position.x > transform.position.x ? -1f : 1f;
        transform.localScale = new Vector3(dir, 1, 1);

        // Oyuncu ölüm kontrolü
        var p1 = player.GetComponent<PlayerController>();
        var p2 = player.GetComponent<PlayerController2>();
        var p3 = player.GetComponent<PlayerController3>();
        bool isPlayerDead = (p1 != null && p1.isDead) || (p2 != null && p2.isDead) || (p3 != null && p3.isDead);

        if (isPlayerDead)
        {
            StopMoving();
            return;
        }

        if (distance <= meleeAttackDistance)
        {
            StopMoving();
            if (Time.time >= nextMeleeTime) AttackMelee();
        }
        else if (distance <= rangedAttackDistance)
        {
            StopMoving();
            if (Time.time >= nextRangedTime) AttackRanged();
        }
        else if (distance <= chaseDistance)
        {
            anim.SetFloat("Speed", 1f);
            rb.velocity = new Vector2((dir == -1f ? 1f : -1f) * moveSpeed, rb.velocity.y);
        }
        else
        {
            StopMoving();
        }
    }

    void StopMoving()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
        anim.SetFloat("Speed", 0f);
    }

    void AttackMelee()
    {
        nextMeleeTime = Time.time + meleeCooldown;
        anim.SetTrigger("MeleeAttack");

        // --- YAKIN SALDIRI SESİ ---
        if (audioSource != null && meleeAttackSound != null)
        {
            audioSource.PlayOneShot(meleeAttackSound);
        }

        Invoke("ApplyMeleeDamage", 0.4f);
    }

    void ApplyMeleeDamage()
    {
        if (isDead || player == null) return;
        
        float dist = Vector2.Distance(bossCollider.bounds.ClosestPoint(player.position), player.position);
        if (dist <= meleeAttackDistance + 1f)
        {
            PlayerController p1 = player.GetComponent<PlayerController>();
            PlayerController2 p2 = player.GetComponent<PlayerController2>();
            PlayerController3 p3 = player.GetComponent<PlayerController3>();
            if (p1 != null) p1.TakeDamage(meleeDamage);
            if (p2 != null) p2.TakeDamage(meleeDamage);
            if (p3 != null) p3.TakeDamage(meleeDamage);
        }
    }

    void AttackRanged()
    {
        nextRangedTime = Time.time + rangedCooldown;
        anim.SetTrigger("RangedAttack");

        // --- UZAK SALDIRI SESİ ---
        if (audioSource != null && rangedAttackSound != null)
        {
            audioSource.PlayOneShot(rangedAttackSound);
        }

        Invoke("Shoot", 0.5f);
    }

    void Shoot()
    {
        if (isDead || player == null || projectilePrefab == null || firePoint == null) return;
        
        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        float shootDir = player.position.x > transform.position.x ? 1f : -1f;
        bullet.GetComponent<Boss2Projectile>().Setup(shootDir);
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
        if (isDead) return;
        isDead = true;
        
        StopMoving();
        rb.gravityScale = 0;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        bossCollider.enabled = false;

        // --- ÖLME SESİ ---
        if (dieSound != null)
        {
            AudioSource.PlayClipAtPoint(dieSound, transform.position);
        }

        anim.ResetTrigger("Hurt");
        anim.ResetTrigger("MeleeAttack");
        anim.ResetTrigger("RangedAttack");
        anim.Play("Death");

        if (healthBarFill != null && healthBarFill.transform.parent != null) 
            healthBarFill.transform.parent.gameObject.SetActive(false);
        
        if (player != null)
        {
            PlayerController p1 = player.GetComponent<PlayerController>();
            PlayerController2 p2 = player.GetComponent<PlayerController2>();
            PlayerController3 p3 = player.GetComponent<PlayerController3>();
            if (p1 != null) p1.AddScore(bossScoreReward);
            if (p2 != null) p2.AddScore(bossScoreReward);
            if (p3 != null) p3.AddScore(bossScoreReward);
        }

        LevelManager lm = FindObjectOfType<LevelManager>();
        if (lm != null) lm.PuanKazan(bossScoreReward);

        CustomArenaManager arenaManager = FindObjectOfType<CustomArenaManager>();
        if (arenaManager != null) arenaManager.BossOldu();

        this.enabled = false;
        Destroy(gameObject, 3f);
    }
}