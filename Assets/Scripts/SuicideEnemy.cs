using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuicideEnemy : MonoBehaviour
{
    #region Configurable parameters

    [Header("Movement")]
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float linearDrag = 2f;

    [Header("Health")]
    [SerializeField] int health = 1;
    [SerializeField] LayerMask damageLayer;

    [Header("Explode")]
    [SerializeField] GameObject explosionEffect;
    [SerializeField] AudioClip explosionSound;
    [SerializeField] float explosionCountdown;

    [Header("Wall, Ground and player-check")]
    [SerializeField] Vector2 wallCheckPosition;
    [SerializeField] Vector2 groundCheckPosition;
    [SerializeField] Vector2 detectionCircleOffset;
    [SerializeField] LayerMask flipLayer;
    [SerializeField] Transform player;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] float checkRadius = 1f;
    [SerializeField] float detectionRadius = 0.5f;

    #endregion
    #region Private variables

    float standardLocalScaleY;
    int horizontalDirection = 1;
    bool isDead = false;

    #endregion
    #region Chached references

    Rigidbody2D suicideEnemyRigidbody;
    Animator suicideAnimator;

    #endregion
    #region Functions

    private void Start()
    {
        standardLocalScaleY = transform.localScale.y;
        suicideEnemyRigidbody = GetComponent<Rigidbody2D>();
        suicideAnimator = GetComponentInChildren<Animator>();
    }

    private void FixedUpdate()
    {
        if (isDead) { return; }

        Move();
        Flip();
        DetectPlayer();

        ApplyLinearDrag();
    }

    void Move()
    {
        float velocityX = horizontalDirection * movementSpeed;
        suicideEnemyRigidbody.linearVelocity = new Vector2(velocityX, suicideEnemyRigidbody.linearVelocity.y);

        bool isRunning = Mathf.Abs(suicideEnemyRigidbody.linearVelocity.x) > 0.2f; //Mathf.Abs return the absolut value of f.
        suicideAnimator.SetBool("IsRunning", isRunning);
    }

    void Flip()
    {
        Vector2 relativeWallCheckPosition = (Vector2)transform.position + new Vector2(horizontalDirection * wallCheckPosition.x, wallCheckPosition.y);
        bool wallChecked = Physics2D.OverlapCircle(relativeWallCheckPosition, checkRadius, flipLayer);

        Vector2 relativeGroundCheckPosition = (Vector2)transform.position + new Vector2(horizontalDirection * groundCheckPosition.x, groundCheckPosition.y);
        bool groundChecked = Physics2D.OverlapCircle(relativeGroundCheckPosition, checkRadius, flipLayer);

        if (wallChecked || !groundChecked)
        {
            horizontalDirection = -horizontalDirection;
            transform.localScale = new Vector2(horizontalDirection, standardLocalScaleY);
        }
    }

    void DetectPlayer()
    {
        Vector2 relativeDetectionArea = (Vector2)transform.position + new Vector2(horizontalDirection * detectionCircleOffset.x, detectionCircleOffset.y);
        bool playerDetected = Physics2D.OverlapCircle(relativeDetectionArea, detectionRadius, playerLayer);

        if (!playerDetected)
        {
            return;
        }

        Vector2 raycastDirection = (Vector2)player.position - relativeDetectionArea;

        float playerDistance = Vector2.Distance(player.position, relativeDetectionArea);

        bool playerObstructed = Physics2D.Raycast(relativeDetectionArea, raycastDirection.normalized, playerDistance, flipLayer);
        Debug.DrawLine(relativeDetectionArea, relativeDetectionArea + (raycastDirection.normalized * detectionRadius));

        if (!playerObstructed)
        {
            StartCoroutine(Explode());
        }
    }

    void ApplyLinearDrag()
    {
        if (Mathf.Abs(horizontalDirection) < 0.4f)
        {
            suicideEnemyRigidbody.linearDamping = linearDrag;
        }
        else
        {
            suicideEnemyRigidbody.linearDamping = 0f;
        }
    }

    void TakeDamage()
    {
        health--;

        if (health <= 0)
        {
            StartCoroutine(Explode());
        }
    }

    IEnumerator Explode()
    {
        suicideAnimator.SetBool("IsExploding", true);
        
        isDead = true;
        suicideEnemyRigidbody.linearVelocity = new Vector2(0, suicideEnemyRigidbody.linearVelocity.y);
        
        yield return new WaitForSeconds(explosionCountdown);
        
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
            
        isDead = true;
        Destroy(gameObject);
    }

    #endregion
    #region Message functions

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Slash"))
        {
            TakeDamage();
        }

        if (other.gameObject.CompareTag("Revolver"))
        {
            TakeDamage();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere((Vector2)transform.position + wallCheckPosition, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + groundCheckPosition, checkRadius);

        Gizmos.DrawWireSphere((Vector2)transform.position + detectionCircleOffset, detectionRadius);
    }

    #endregion
}
