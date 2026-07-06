using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossLevel1Controller : MonoBehaviour
{
    public enum BossState { Idle, RangedAttack, MeleeAttack, Dead }
    [Header("Yapay Zeka Durumu")]
    public BossState currentState = BossState.Idle;

    [Header("Hedef Ayarları")]
    public Transform player;
    public float rangedAttackDistance = 10f; 
    public float meleeAttackDistance = 2.5f;  

    [Header("Yakın Saldırı Ayarları")]
    public int meleeDamage = 25;
    public float meleeCooldown = 1.5f;
    public float meleeAttackDelay = 0.4f;
    private float nextMeleeTime = 0f;

    [Header("Uzak Saldırı (DÜZ) Ayarları")]
    public GameObject straightProjectilePrefab; 
    public Transform straightFirePoint; 
    
    [Header("Uzak Saldırı (HAVAN/YUKARI) Ayarları")]
    public GameObject arcProjectilePrefab;
    public Transform arcFirePoint; 

    [Header("Genel Uzak Saldırı Ayarları")]
    public float rangedCooldown = 2.5f;
    public float rangedAttackDelay = 0.5f;
    private float nextRangedTime = 0f;

    [Header("Can Ayarları")]
    public int maxHealth = 400;
    private int currentHealth;
    public Image healthBarFill; 
    private bool isDead = false;

    [Header("Ödül Ayarları")]
    public int bossScoreReward = 1000;

    [Header("Ses Ayarları (DÜZELTİLDİ)")]
    public AudioClip meleeAttackSound;   // Yakın mesafe saldırı sesi
    public AudioClip straightShotSound;  // Düz mermi atış sesi
    public AudioClip arcShotSound;       // Kavisli bomba/havan atış sesi
    public AudioClip dieSound;           // Ölme sesi
    private AudioSource audioSource;

    private Animator anim;
    private Rigidbody2D rb;

    private PlayerController player1Script;
    private PlayerController2 player2Script;
    private PlayerController3 player3Script;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;

        FindPlayerDynamically();
    }

    void Update()
    {
        if (isDead) return;

        if (player == null)
        {
            FindPlayerDynamically();
            if (player == null) return; 
        }

        bool isPlayerDead = (player1Script != null && player1Script.isDead) || 
                            (player2Script != null && player2Script.isDead) ||
                            (player3Script != null && player3Script.isDead);
        if (isPlayerDead)
        {
            currentState = BossState.Idle;
            return;
        }

        float facingDirection = player.position.x > transform.position.x ? -1f : 1f;
        transform.localScale = new Vector3(facingDirection, 1, 1);

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= meleeAttackDistance)
        {
            currentState = BossState.MeleeAttack;
            if (Time.time >= nextMeleeTime) ExecuteMeleeAttack();
        }
        else if (distanceToPlayer <= rangedAttackDistance)
        {
            currentState = BossState.RangedAttack;
            if (Time.time >= nextRangedTime) ExecuteRangedAttack();
        }
        else
        {
            currentState = BossState.Idle;
        }
    }

    void FindPlayerDynamically()
    {
        GameObject targetPlayer = GameObject.FindWithTag("Player");
        if (targetPlayer != null)
        {
            player = targetPlayer.transform;
            player1Script = targetPlayer.GetComponent<PlayerController>();
            player2Script = targetPlayer.GetComponent<PlayerController2>();
            player3Script = targetPlayer.GetComponent<PlayerController3>();
        }
    }

    void ExecuteMeleeAttack()
    {
        nextMeleeTime = Time.time + meleeCooldown;
        anim.SetTrigger("MeleeAttack"); 

        // Yakın saldırı sesi
        if (audioSource != null && meleeAttackSound != null)
        {
            audioSource.PlayOneShot(meleeAttackSound);
        }

        Invoke("PerformMeleeDamage", meleeAttackDelay);
    }

    void PerformMeleeDamage()
    {
        if (isDead || player == null) return;
        if (Vector2.Distance(transform.position, player.position) <= meleeAttackDistance)
        {
            if (player1Script != null && !player1Script.isDead) player1Script.TakeDamage(meleeDamage);
            if (player2Script != null && !player2Script.isDead) player2Script.TakeDamage(meleeDamage);
            if (player3Script != null && !player3Script.isDead) player3Script.TakeDamage(meleeDamage);
        }
    }

    void ExecuteRangedAttack()
    {
        nextRangedTime = Time.time + rangedCooldown;
        int randomShot = Random.Range(0, 2); 

        if (randomShot == 0 && straightProjectilePrefab != null && straightFirePoint != null)
        {
            anim.SetTrigger("StraightShot");

            // Düz atış sesi
            if (audioSource != null && straightShotSound != null)
            {
                audioSource.PlayOneShot(straightShotSound);
            }

            Invoke("ShootStraight", rangedAttackDelay);
        }
        else if (randomShot == 1 && arcProjectilePrefab != null && arcFirePoint != null)
        {
            anim.SetTrigger("ArcShot");

            // Kavisli/Havan atış sesi
            if (audioSource != null && arcShotSound != null)
            {
                audioSource.PlayOneShot(arcShotSound);
            }

            Invoke("ShootArc", rangedAttackDelay);
        }
    }

    void ShootStraight()
    {
        if (isDead || player == null) return;
        GameObject bullet = Instantiate(straightProjectilePrefab, straightFirePoint.position, Quaternion.identity);
        float actualDirection = player.position.x > transform.position.x ? 1f : -1f;
        bullet.GetComponent<BossStraightProjectile>().Setup(actualDirection);
    }

    void ShootArc()
    {
        if (isDead || player == null) return;
        GameObject bomb = Instantiate(arcProjectilePrefab, arcFirePoint.position, Quaternion.identity);
        float actualDirection = player.position.x > transform.position.x ? 1f : -1f;
        bomb.GetComponent<BossArcProjectile>().Setup(actualDirection);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (healthBarFill != null) healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        anim.SetTrigger("Hurt");
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        currentState = BossState.Dead;
        anim.SetBool("isDead", true);

        // Ölme sesi (PlayClipAtPoint ile yok olma bağımsızlığı)
        if (dieSound != null)
        {
            AudioSource.PlayClipAtPoint(dieSound, transform.position);
        }

        if (healthBarFill != null && healthBarFill.transform.parent != null) 
            healthBarFill.transform.parent.gameObject.SetActive(false);

        if (player1Script != null) player1Script.AddScore(bossScoreReward);
        if (player2Script != null) player2Script.AddScore(bossScoreReward);
        if (player3Script != null) player3Script.AddScore(bossScoreReward);

        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null) levelManager.PuanKazan(bossScoreReward);

        CustomArenaManager arenaManager = FindObjectOfType<CustomArenaManager>();
        if (arenaManager != null) arenaManager.BossOldu();

        GetComponent<Collider2D>().enabled = false;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        
        this.enabled = false;
        Destroy(gameObject, 3f);
    }
}