using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] int health = 20;
    [SerializeField] LayerMask damagingLayers;
    [Header("Basic fire")]
    [SerializeField] GameObject projectile;
    [SerializeField] Transform playerTransform;
    [SerializeField] AudioClip basicFireSound;
    [SerializeField] Transform basicBulletSpawn;
    [SerializeField] float basicBulletSpawnRadius;
    [SerializeField] float shootingCooldown = 3;
    [SerializeField] float attackRange = 5f;
    [SerializeField] GameObject turretEffect;
    [SerializeField] GameObject turret;
    [Header("Lob fire")]
    [SerializeField] GameObject lobProjectile;
    [SerializeField] Vector2 lobBulletSpawnPos;
    [SerializeField] AudioClip mortarSendSound;
    [SerializeField] float lobBulletSpawnRadius;
    [SerializeField] GameObject mortar;
    [Header("Death")]
    [SerializeField] AudioClip deathSound;


    Rigidbody2D bossRigidbody;
    bool playerDetected = false;
    int fireCounter;

    ScoreManager scoreManager;
    ScreenShake screenShakeScript;

    //We don't wanna get any errors if the player is dead
    void Start()
    {
        bossRigidbody = GetComponent<Rigidbody2D>();
        scoreManager = FindObjectOfType<ScoreManager>();
        screenShakeScript = FindObjectOfType<ScreenShake>();

        if (playerTransform == null ) { return; }
        StartCoroutine(Shoot());
    }

   //Take damage, but if I have zero hp I die
    void TakeDamage()
    {
        health--;

        if (health <= 0) 
        {
            Die();
        }
    }

    void Die()
    {
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        screenShakeScript.TriggerShake(0.4f);
        scoreManager.AddScore(50);
        Destroy(gameObject);
    }

    bool PlayerDetected()
    {
        //If the player is close enough, return true
        //Else return false

        if (Vector2.Distance(playerTransform.position, transform.position) >= attackRange)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    //If the player is detected then shoot, when firecounter is divideble by 3 then shoot lobpojectile
    IEnumerator Shoot()
    {
        while (true)
        {
            if (playerTransform == null) { yield break; }
            
            playerDetected = PlayerDetected();

            if (playerDetected)
            {
                GameObject newBasicProjectile = Instantiate(projectile, basicBulletSpawn.position, Quaternion.identity);
                Physics2D.IgnoreCollision(newBasicProjectile.GetComponent<Collider2D>(), GetComponent<Collider2D>());
                Vector2 projectileDirection = (playerTransform.position - basicBulletSpawn.position).normalized;
                turret.transform.right = -projectileDirection;
                newBasicProjectile.GetComponent<BossProjectile>().SetFreeDirection(projectileDirection);

                if (turretEffect != null)
                {
                    Instantiate(turretEffect, basicBulletSpawn.position, Quaternion.identity);
                }
                if (basicFireSound != null)
                {
                    AudioSource.PlayClipAtPoint(basicFireSound, transform.position);
                }

                fireCounter++;
                float result = (float)fireCounter / 3;

                if (result == (int)result)
                {
                    Vector2 relativeLobBulletSpawnPos = (Vector2)transform.position + new Vector2(lobBulletSpawnPos.x, lobBulletSpawnPos.y);
                    Instantiate(lobProjectile, relativeLobBulletSpawnPos, Quaternion.identity);

                    if (mortarSendSound != null)
                    {
                        AudioSource.PlayClipAtPoint(mortarSendSound, transform.position);
                    }
                }

                yield return new WaitForSeconds(shootingCooldown);
            }

            yield return new WaitForEndOfFrame();
        }
    }

    //Take damage by projectile
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Slash"))
        {
            TakeDamage();
        }
        if (other.gameObject.CompareTag("Revolver"))
        {
            TakeDamage();
            TakeDamage();
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.black;

        Gizmos.DrawWireSphere(basicBulletSpawn.position, basicBulletSpawnRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + lobBulletSpawnPos, lobBulletSpawnRadius);
    }
}
