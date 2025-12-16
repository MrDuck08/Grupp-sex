using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadiationEnemyHealthAndShield : MonoBehaviour
{
    #region Configurable parameters

    [Header("Health & Shield")]
    [SerializeField] int health = 1;
    [SerializeField] int shield = 3;
    [SerializeField] float shieldGenerationTimer = 3f;
    [SerializeField] LayerMask damageLayer;

    [Header("Death")]
    [SerializeField] GameObject deathEffect;
    [SerializeField] AudioClip engineDieSound;
    [SerializeField] AudioClip deathSound;

    #endregion

    #region Private variables

    int selectedShieldValue;
    bool isDead = false;
    bool isGenerating = false;
    Coroutine currentShieldGenerationRoutine;

    #endregion

    #region Chached references

    Animator enemyAnimator;
    Player playerScript;
    AudioSource audioSource;
    ScreenShake screenShake;

    #endregion

    #region Functions

    private void Start()
    {
        selectedShieldValue = shield;
        enemyAnimator = GetComponentInChildren<Animator>();
        playerScript = FindObjectOfType<Player>();
        audioSource = GetComponent<AudioSource>();
        screenShake = FindObjectOfType<ScreenShake>();
    }

    private void FixedUpdate()
    {
        if (isDead) { return; }


        if (shield < selectedShieldValue && !isGenerating)
        {
            currentShieldGenerationRoutine = StartCoroutine(GenerateShield());
        }
    }

    void PlaySound(AudioClip soundToPlay)
    {
        audioSource.clip = soundToPlay;
        audioSource.Play();
    }

    void TakeShieldDamage()
    {
        if (isGenerating && currentShieldGenerationRoutine != null)
        {
            StopCoroutine(currentShieldGenerationRoutine);
            currentShieldGenerationRoutine = null;
            isGenerating = false;
        }

        shield--;

        if (shield <= -1)
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        health--;

        if (health <= 0)
        {
            StartCoroutine(Die());
        }
    }

    #endregion

    #region Message functions
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Slash"))
        {
            TakeShieldDamage();
            TakeShieldDamage();
        }

        if (other.gameObject.CompareTag("Revolver"))
        {
            TakeShieldDamage();
            TakeShieldDamage();
            TakeShieldDamage();
            TakeShieldDamage();
        }
    }

    #endregion

    #region Coroutines

    IEnumerator GenerateShield()
    {
        isGenerating = true;

        yield return new WaitForSeconds(shieldGenerationTimer);

        shield++;

        isGenerating = false;
    }

    IEnumerator Die()
    {
        isDead = true;
        enemyAnimator.SetBool("IsDead", isDead);
        PlaySound(engineDieSound);

        yield return new WaitForSeconds(1);

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        screenShake.TriggerShake(0.2f);
        playerScript.BulletPerKill(1);
        playerScript.KillRegen();
        Destroy(gameObject);
    }

    #endregion
}
