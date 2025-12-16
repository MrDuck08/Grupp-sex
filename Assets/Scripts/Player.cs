using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    #region Configurable parameters

    [Header("Movement")]
    [SerializeField] float movementAcceleration = 40f;
    [SerializeField] float maxMoveSpeed = 15f;
    [SerializeField] float linearDrag = 2f;

    [Header("Jumping")]
    [SerializeField] float jumpForce = 25f;
    [SerializeField] LayerMask jumpableLayers;
    [SerializeField] Vector2 groundCheckPosition = new Vector2 (0.0f,-0.25f); 
    [SerializeField] float checkRadius = 0.25f;
    [SerializeField] float coyoteTime = 0.2f;

    [Header("Slash")]
    [SerializeField] GameObject slashSpawn;
    [SerializeField] float slashShootCooldown = 0.25f;
    [SerializeField] float slashSpawnRadius;
    [SerializeField] Vector2 slashSpawnOffset;
    [SerializeField] Vector2 projectileSpwnUp = new Vector2(0, 0.05f);

    [Header("Revolver")]
    [SerializeField] GameObject RevolverBullet;
    [SerializeField] int numberOfBullets = 6;
    [SerializeField] Vector2 bulletSpeed = new Vector2(40f, 0f);
    [SerializeField] float revolverCooldown = 3f;
    [SerializeField] TextMeshProUGUI ammoText;

    [Header("Dashing")]
    [SerializeField] float dashSpeed = 30f;
    [SerializeField] Vector2 dashSpeedY = new Vector2(0, 25);
    [SerializeField] Vector2 dashSpeedXY = new Vector2(25, 25);
    [SerializeField] Vector2 leftDashSpeedXY = new Vector2(-25, 25);
    [SerializeField] float dashCooldown = 1f;
    [SerializeField] float dashmovmentLock = 0.2f;

    [Header("Health & Shield")]
    [SerializeField] int health = 1;
    [SerializeField] int shield = 2;
    [SerializeField] Image healthBar;
    [SerializeField] Image shieldBar;
    [SerializeField] LayerMask damageLayer;
    [SerializeField] LayerMask explosionLayer;

    [Header("Death")]
    [SerializeField] GameObject deathEffect;
    [SerializeField] AudioClip deathSound;
    [SerializeField] GameObject gameOverCanvas;

    [Header("Knockback")]
    [SerializeField] Vector2 knockbackforce = new Vector2(1, 1);
    [SerializeField] float knockbacktime = 0.5f;

    [Header("Sound")]
    [SerializeField] AudioClip slashSound, gunShotSound, reloadSound;
    [SerializeField] float animationCooldown = 0.25f;

    [Header("Radiation")]
    [SerializeField] float radiationTickInterval = 0.75f;
    [SerializeField] int radiationDamage = 10;
    #endregion

    #region Private variables

    Vector2 movementInput;
    Vector2 playerVelocity;
    float coyoteTimer;
    float horizontalDirection = 1;

    int maxHealth;
    int maxShield;

    bool dashLock = false;
    bool isDash = false;
    bool isDead = false;
    bool movmentLock = false;
    bool willShootSlash;
    bool revolverShoot = false;
    bool changeingDirection => (myRigidbody.linearVelocity.x > 0f && horizontalDirection < 0f) || (myRigidbody.linearVelocity.x < 0f && horizontalDirection > 0f);

    Coroutine currentRadiationRoutine;

    #endregion

    #region Cached references

    Rigidbody2D myRigidbody;
    Animator myAnimator;
    AudioSource audioSource;

    ScoreManager scoreManager;
    SceneLoader sceneLoader;
    PlayerRadiationDamageControl playerRadiationDamageControl;


    #endregion

    #region Functions

    // Start is called before the first frame update
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponentInChildren<Animator>();

        audioSource = GetComponent<AudioSource>();
        playerRadiationDamageControl = GetComponent<PlayerRadiationDamageControl>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        scoreManager = FindObjectOfType<ScoreManager>();

        gameOverCanvas.SetActive(false);
        Time.timeScale = 1f;
        maxShield = shield;
        maxHealth = health;

        if (slashSound == null)
        {
            Debug.LogError("No AudioSource found");
        }

        if (gunShotSound == null)
        {
            Debug.LogError("No AudioSource found");
        }

        if (reloadSound == null)
        {
            Debug.LogError("No AudioSource found");
        }
    }

    // Update is called once per frame
    void Update()
    {
        horizontalDirection = movementInput.x;
    }

    void FixedUpdate()
    {
        if (isDead) { return; }

        if (shield > maxShield)
        {
            shield = 50;
        }

        if (isDash) { return; }
        if (movmentLock) { return; }


        Moving();
        Flip();
        ApplyLinearDrag();

        Vector2 relativeGroundCheckPoition = (Vector2)transform.position + new Vector2(horizontalDirection * groundCheckPosition.x, groundCheckPosition.y);

        bool grounded = Physics2D.OverlapCircle(relativeGroundCheckPoition, checkRadius, jumpableLayers);
        if (grounded)
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if (myRigidbody.linearVelocity.y == 0 || grounded)
        {
            myAnimator.SetBool("IsFalling", false);
            myAnimator.SetBool("IsJumping", false);
        }
        else if (myRigidbody.linearVelocity.y > 1f)
        {
            myAnimator.SetBool("IsFalling", false);
            myAnimator.SetBool("IsJumping", true);
        }
        else if (myRigidbody.linearVelocity.y < -1f)
        {
            myAnimator.SetBool("IsFalling", true);
            myAnimator.SetBool("IsJumping", false);
        }
    }

    void Die()
    {
        gameOverCanvas.SetActive(true);
        Time.timeScale = 0f;

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        isDead = true;
        Destroy(gameObject);
    }

    void ApplyLinearDrag()
    {
        if (Mathf.Abs(horizontalDirection) < 0.4f || changeingDirection)
        {
            myRigidbody.linearDamping = linearDrag;
        }

        else
        {
            myRigidbody.linearDamping = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (myRigidbody.IsTouchingLayers(damageLayer) || (collision.gameObject.CompareTag("BossProjectile")))
        {
            if (shield <= 0)
            {
                TakeDamage(25);

                return;
            }
            TakeShieldDamage(25);
        }  
        else if (collision.gameObject.CompareTag("BossLob"))
        {
            if (shield <= 0)
            {
                TakeDamage(50);

                return;
            }
            TakeShieldDamage(50);
        }
    }

    void Moving()
    {
        playerVelocity = new Vector2(movementInput.x * movementAcceleration, myRigidbody.linearVelocity.y);
        myRigidbody.linearVelocity = playerVelocity;

        if (Mathf.Abs(myRigidbody.linearVelocity.x) > maxMoveSpeed)
        {
            myRigidbody.linearVelocity = new Vector2(Mathf.Sign(myRigidbody.linearVelocity.x) * maxMoveSpeed, myRigidbody.linearVelocity.y);
        }

        bool isRunning = Mathf.Abs(myRigidbody.linearVelocity.x) > 0.2f; //Mathf.Abs return the absolut value of f.
        myAnimator.SetBool("IsRunning", isRunning);

        if (willShootSlash)
        {
            myAnimator.SetBool("IsRunSlashing", isRunning);
        }
    }

    void Flip()
    {
        if (Mathf.Abs(myRigidbody.linearVelocity.x) < 0.2f) { return; }

        transform.localScale = new Vector2(Mathf.Sign(myRigidbody.linearVelocity.x), 1);
        horizontalDirection = -horizontalDirection;
    }

    #endregion

    #region Health
    void TakeShieldDamage(int damageAmount)
    {
        if (damageAmount == 50 && shield == 25)
        {
            TakeDamage(25);
        }

        if (shield <= 0)
        {
            return;
        }

        shield -= damageAmount;
        shieldBar.fillAmount = (float)shield / (float)maxShield;
    }

    void TakeDamage(int takeHealthDamage)
    {
        health -= takeHealthDamage;

        healthBar.fillAmount = (float)health / (float)maxHealth;

        if (health <= 0)
        {
            Die();
        }
    }
    public void KillRegen()
    {
        if (shield == 50)
        {
            return;
        }
        shield += 25;
        shieldBar.fillAmount = (float)shield / (float)maxShield;
    }

    public void TakeExplosionDamage()
    {
        if (shield <= 0)
        {
            TakeDamage(50);

            return;
        }
        TakeShieldDamage(50);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(KnockBackRoutine());
        }
    }

    public void ApplyRadiation()
    {
        if (currentRadiationRoutine == null)
        {
            currentRadiationRoutine = StartCoroutine(RadiationRoutine());
        }
    }
    public void StopRadiation()
    {
        if (currentRadiationRoutine == null) { return; }
        StopCoroutine(currentRadiationRoutine);
        currentRadiationRoutine = null;
    }

    IEnumerator RadiationRoutine()
    {
        while (true)
        {
            if (shield <= 0)
            {
                TakeDamage(radiationDamage);
            }

            TakeShieldDamage(radiationDamage);

            yield return new WaitForSeconds(radiationTickInterval);
        }
    }
    #endregion

    #region Movment
    void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if (myRigidbody.linearVelocity.y > 0f)
        {
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, myRigidbody.linearVelocity.y * 0.5f);

        }

        if (coyoteTimer > 0f && value.isPressed)
        {
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, 0);
            myRigidbody.linearVelocity += new Vector2(0, jumpForce);
        }
        else
        {
            coyoteTimer = 0f;
        }
    }

    void OnDash()
    {
        if (dashLock) { return; }

        if (Mathf.Abs(movementInput.x) > Mathf.Epsilon)
        {
            myRigidbody.linearVelocity = dashSpeed * movementInput;

            StartCoroutine(DashCooldownRoutine());
            StartCoroutine(DashMovmwntLockRoutine());
        }

        if (movementInput.y > Mathf.Epsilon)
        {
            myRigidbody.linearVelocity = dashSpeedY;

            StartCoroutine(DashCooldownRoutine());
            StartCoroutine(DashMovmwntLockRoutine());
        }

        if (movementInput.y > Mathf.Epsilon && movementInput.x > Mathf.Epsilon)
        {
            myRigidbody.linearVelocity = dashSpeedXY;

            StartCoroutine(DashCooldownRoutine());
            StartCoroutine(DashMovmwntLockRoutine());
        }

        if (movementInput.y > Mathf.Epsilon && -movementInput.x > Mathf.Epsilon)
        {
            myRigidbody.linearVelocity = leftDashSpeedXY;

            StartCoroutine(DashCooldownRoutine());
            StartCoroutine(DashMovmwntLockRoutine());
        }
    }

    IEnumerator DashCooldownRoutine()
    {
        dashLock = true;

        yield return new WaitForSeconds(dashCooldown);

        dashLock = false;
    }

    IEnumerator DashMovmwntLockRoutine()
    {
        isDash = true;

        yield return new WaitForSeconds(dashmovmentLock);

        isDash = false;
    }

    IEnumerator KnockBackRoutine()
    {
        movmentLock = true;
        myAnimator.SetBool("IsJumping", true);
        myRigidbody.linearVelocity = new Vector2(-transform.localScale.x * knockbackforce.x, knockbackforce.y);
        KnockBackDamage();

        yield return new WaitForSeconds(knockbacktime);

        myAnimator.SetBool("IsJumping", false);
        movmentLock = false;
    }

    void KnockBackDamage() 
    {
        if (shield <= 0)
        {
            TakeDamage(10);

            return;
        }
        TakeShieldDamage(10);
    }
    #endregion

    #region Attacking

    void OnSlash()
    {
        if (willShootSlash) { return; }

        PlaySound(slashSound);

        Vector2 projectileSpawnPosition = (Vector2)transform.position + new Vector2(slashSpawnOffset.x * horizontalDirection, slashSpawnOffset.y);
        GameObject newSlash = Instantiate(slashSpawn, projectileSpawnPosition, Quaternion.identity);
        myAnimator.SetBool("IsSlashing", newSlash);

        StartCoroutine(SlashShootCoreroutine());
    }

    void OnFire()
    {
        if(willShootSlash) { return; }
     
        if (revolverShoot)
        {
            return;
        }

        if (numberOfBullets == 0)
        {
            return;
        }

        GameObject newRevolverBullet = Instantiate(RevolverBullet, (Vector2)transform.position + projectileSpwnUp, Quaternion.identity);

        newRevolverBullet.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(transform.localScale.x * bulletSpeed.x, bulletSpeed.y);

        myAnimator.SetBool("IsRevolver", newRevolverBullet);

        numberOfBullets--;
        ammoText.text = numberOfBullets + ("x");

        StartCoroutine(SlashShootCoreroutine());
        StartCoroutine(RevolverCoreroutine());
        StartCoroutine(FireAnimationCooldown());
    }

    IEnumerator RevolverCoreroutine()
    {
        revolverShoot = true;

        yield return new WaitForSeconds(revolverCooldown);

        revolverShoot = false;
    }

    IEnumerator FireAnimationCooldown()
    {
        myAnimator.SetBool("IsRevolver", true);

        yield return new WaitForSeconds(animationCooldown);

        PlaySound(gunShotSound);

        myAnimator.SetBool("IsRevolver", false);
    }

    IEnumerator SlashShootCoreroutine()
    {
        willShootSlash = true;

        yield return new WaitForSeconds(slashShootCooldown);

        willShootSlash = false;
        myAnimator.SetBool("IsRevolver", willShootSlash);
        myAnimator.SetBool("IsSlashing", willShootSlash);
        myAnimator.SetBool("IsRunSlashing", willShootSlash);
    }

    public void BulletPerKill(int BulletsToAdd)
    {
        if (numberOfBullets == 6)
        {
            return;
        }

        PlaySound(reloadSound);

        numberOfBullets += BulletsToAdd;

        ammoText.text = numberOfBullets + ("x");
    }
    #endregion

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + groundCheckPosition, checkRadius);
    }

    private void PlaySound(AudioClip soundToPlay)
    {
        audioSource.clip = soundToPlay;
        audioSource.Play();
    }
    void OnReset()
    {
        scoreManager.ResetScore();
        sceneLoader.ReloadScene();
    }
}
