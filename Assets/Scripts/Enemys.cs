using System.Collections;
using UnityEngine;

public class Enemys : MonoBehaviour
{
    #region Configurable parameters

    [Header("Movement")]
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float linearDrag = 2f;

    [Header("Health & Shield")]
    [SerializeField] int health = 1;
    [SerializeField] int shield = 3;
    [SerializeField] float shieldGenerationTimer = 3f;
    [SerializeField] GameObject shieldSprite;
    [SerializeField] Collider2D shieldCollider;
    [SerializeField] LayerMask damageLayer;

    [Header("Death")]
    [SerializeField] GameObject deathEffect;
    [SerializeField] AudioClip deathSound;

    [Header("Wall, Ground, Enemy and player-check")]
    [SerializeField] Vector2 wallCheckPosition;
    [SerializeField] Vector2 groundCheckPosition;
    [SerializeField] Vector2 behindCheckPosition;
    [SerializeField] Vector2 detectionAreaSize;
    [SerializeField] Vector2 detectionAreaOffset;
    [SerializeField] float checkRadius = 1f;
    [SerializeField] LayerMask flipLayer;
    [SerializeField] LayerMask player;
    [SerializeField] GameObject questionMark;
    [SerializeField] GameObject exclamationMark;

    [Header("Shooting")]
    [SerializeField] Vector2 projectileSpawnOffset;
    [SerializeField] float projectileSpawnRadius;
    [SerializeField] float shootingCooldown;
    [SerializeField] float fullyDetectTimer = 1f;
    [SerializeField] GameObject projectile;
    [SerializeField] AudioClip[] shootingSound;

    #endregion
    #region Private variables

    int horizontalDirection = 1;
    int selectedShieldValue;
    int shootCounter;
    bool canShoot = true;
    bool isDead = false;
    bool isGenerating = false;
    Coroutine currentShieldGenerationRoutine;
    Coroutine currentShootRoutine;

    #endregion
    #region Chached references

    Rigidbody2D enemyRigidbody;
    Animator enemyAnimator;

    ScoreManager scoreManager;
    ScreenShake screenShake;
    Player playerScript;

    #endregion
    #region Functions

    private void Start()
    {
        selectedShieldValue = shield;
        enemyRigidbody = GetComponent<Rigidbody2D>();
        enemyAnimator = GetComponentInChildren<Animator>();

        scoreManager = FindObjectOfType<ScoreManager>();
        screenShake = FindObjectOfType<ScreenShake>();
        playerScript = FindObjectOfType<Player>();
    }

    private void FixedUpdate()
    {
        if (isDead) { return; }

        Move();
        Flip();
        DetectPlayer();

        if (shield < selectedShieldValue && !isGenerating)
        {
            currentShieldGenerationRoutine = StartCoroutine(GenerateShield());
        }

        if (shield > 0)
        {
            shieldSprite.SetActive(true);
            shieldCollider.enabled = true;
        }

        ApplyLinearDrag();

        bool isRunning = Mathf.Abs(enemyRigidbody.linearVelocity.x) > 0.2f; //Mathf.Abs return the absolut value of f.
        enemyAnimator.SetBool("IsRunning", isRunning);
    }

    void Move()
    {
        float velocityX = horizontalDirection * movementSpeed;
        enemyRigidbody.linearVelocity = new Vector2(velocityX, enemyRigidbody.linearVelocity.y);
    }

    void Flip()
    {
        Vector2 relativeWallAndEnemyCheckPosition = (Vector2)transform.position + new Vector2(horizontalDirection * wallCheckPosition.x, wallCheckPosition.y);
        bool wallChecked = Physics2D.OverlapCircle(relativeWallAndEnemyCheckPosition, checkRadius, flipLayer);

        Vector2 relativeGroundCheckPosition = (Vector2)transform.position + new Vector2(horizontalDirection * groundCheckPosition.x, groundCheckPosition.y);
        bool groundChecked = Physics2D.OverlapCircle(relativeGroundCheckPosition, checkRadius, flipLayer);

        Vector2 relativeBehindCheck = (Vector2)transform.position + new Vector2(horizontalDirection * behindCheckPosition.x, behindCheckPosition.y);
        bool behindChecked = Physics2D.OverlapCircle(relativeBehindCheck, checkRadius, player);

        if (wallChecked || !groundChecked || behindChecked)
        {
            horizontalDirection = -horizontalDirection;
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * horizontalDirection, transform.localScale.y);
        }
    }

    void DetectPlayer()
    {
        Vector2 relativeDetectionArea = (Vector2)transform.position + new Vector2(horizontalDirection * detectionAreaOffset.x, detectionAreaOffset.y);
        bool playerDetected = Physics2D.OverlapBox(relativeDetectionArea, detectionAreaSize, 0, player);

        if (playerDetected && canShoot)
        {
            questionMark.SetActive(false);
            exclamationMark.SetActive(true);

            canShoot = false;
            enemyRigidbody.linearVelocity = new Vector2(0, enemyRigidbody.linearVelocity.y);
            currentShootRoutine = StartCoroutine(Shoot());
        }
        else if (playerDetected)
        {
            enemyRigidbody.linearVelocity = new Vector2(0, enemyRigidbody.linearVelocity.y);
        }
        else
        {
            if (currentShootRoutine != null)
            {
                StopCoroutine(currentShootRoutine);
            }

            shootCounter = 0;
            currentShootRoutine = null;
            canShoot = true;
            questionMark.SetActive(false);
            exclamationMark.SetActive(false);
        }
    }

    void ApplyLinearDrag()
    {
        if (Mathf.Abs(horizontalDirection) < 0.4f)
        {
            enemyRigidbody.linearDamping = linearDrag;
        }
        else
        {
            enemyRigidbody.linearDamping = 0f;
        }
    }

    void TakeShieldDamage()
    {
            shield--;

            if (isGenerating && currentShieldGenerationRoutine != null)
            {
                StopCoroutine(currentShieldGenerationRoutine);
                currentShieldGenerationRoutine = null;
                isGenerating = false;
            }

            if (shield <= 0)
            {
                shieldSprite.SetActive(false);
                shieldCollider.enabled = false;
            }

            if (shield < 0)
            {
                TakeDamage();
            }        
    }

    void TakeDamage()
    {
        health--;

        if (health <= 1)
        {
            StartCoroutine(Die());
        }
    }

    IEnumerator Die()
    {
        isDead = true;
        enemyAnimator.SetBool("IsDead", isDead);
        GetComponent<BoxCollider2D>().enabled = false;
        enemyRigidbody.gravityScale = 0;

        yield return new WaitForSeconds(1);

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        scoreManager.AddScore(10);
        playerScript.BulletPerKill(1);
        playerScript.KillRegen();
        screenShake.TriggerShake(0.2f);
        Destroy(gameObject);
    }

    #endregion
    #region Message functions

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Slash"))
        {
            Destroy(other.gameObject);
            TakeShieldDamage();
        }
        if (other.gameObject.CompareTag("Revolver"))
        {
            Destroy(other.gameObject);
            TakeShieldDamage();
            TakeShieldDamage();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere((Vector2)transform.position + wallCheckPosition, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + groundCheckPosition, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + behindCheckPosition, checkRadius);

        Gizmos.DrawWireCube((Vector2)transform.position + detectionAreaOffset, detectionAreaSize);

        Gizmos.DrawWireSphere((Vector2)transform.position + projectileSpawnOffset, projectileSpawnRadius);
    }

    #endregion
    #region Coroutines

    IEnumerator Shoot()
    {
        if (isDead) { yield break; }

        if (shootCounter <= 0)
        {
            exclamationMark.SetActive(false);
            questionMark.SetActive(true);

            yield return new WaitForSeconds(fullyDetectTimer);

            exclamationMark.SetActive(true);
            questionMark.SetActive(false);
        }

        enemyAnimator.SetTrigger("Shoot");

        Vector2 projectileSpawnPosition = (Vector2)transform.position + new Vector2(projectileSpawnOffset.x * horizontalDirection, projectileSpawnOffset.y);
        GameObject newProjectile = Instantiate(projectile, projectileSpawnPosition, Quaternion.identity);
        newProjectile.GetComponent<EnemyProjectile>().SetHorizontalDirection(horizontalDirection);

        if (shootingSound != null)
        {
            int currentShotClipIndex = Random.Range(0, shootingSound.Length);
            AudioSource.PlayClipAtPoint(shootingSound[currentShotClipIndex], transform.position);
        }

        shootCounter++;
        canShoot = false;

        yield return new WaitForSeconds(shootingCooldown);

        canShoot = true;
        currentShootRoutine = null;
    }

    IEnumerator GenerateShield()
    {
        isGenerating = true;

        yield return new WaitForSeconds(shieldGenerationTimer);

        shield++;

        isGenerating = false;
    }

    #endregion
}
