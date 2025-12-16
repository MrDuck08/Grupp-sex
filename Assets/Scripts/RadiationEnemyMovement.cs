using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadiationEnemyMovement : MonoBehaviour
{
    #region Configurable parameters
    
    [Header("Movement")]
    [SerializeField] float movementSpeed = 1f;
    [SerializeField] float linearDrag = 2f;
    [SerializeField] float detectPlayerMovementSpeed = 7.5f;

    [Header("Wall, Ground, Enemy and player-check")]
    [SerializeField] Vector2 wallCheckPosition;
    [SerializeField] Vector2 groundCheckPosition;
    [SerializeField] LayerMask flipLayer;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask radiationLayerFlipLayer;
    [SerializeField] LayerMask enemyDetectedPlayerFlipLayer;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] float checkRadius = 0f;
    [SerializeField] float radiationCheckRadius = 0f;

    [Header("Player Detection")]
    [SerializeField] Vector2 frontDetectionAreaSize;
    [SerializeField] Vector2 frontDetectionAreaOffset;
    [SerializeField] Vector2 radiationDetectionAreaSize;
    [SerializeField] Vector2 radiationDetectionAreaOffset;
    [SerializeField] Vector2 radiationDetectionSprintAreaPosition;
    [SerializeField] Vector2 enemyDetectionAreaSize;
    [SerializeField] Vector2 enemyDetectionAreaOffset;
    [SerializeField] Vector2 radiationBackwardsSprint;
    [SerializeField] GameObject radiationArea;
    [SerializeField] float stoppingDistance = 1f;

    [Header("Audio")]
    [SerializeField] AudioClip attackActivationSound;

    #endregion

    #region Private Variables

    int horizontalDirection = 1;
    bool canNotMove = false;
    bool canNotFlip = false;

    #endregion

    #region Cached references

    Rigidbody2D enemyRigidbody;
    Animator enemyAnimator;
    Transform playerTransform;
    AudioSource audioSource;

    #endregion

    #region Functions

    void Start()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        enemyAnimator = GetComponentInChildren<Animator>();
        playerTransform = FindObjectOfType<Player>().transform;
        audioSource = GetComponent<AudioSource>();
        radiationArea.SetActive(false);
    }

    void FixedUpdate()
    {
        Move();
        Flip();
        StopMovementAndFlip();
        ApplyLinearDrag();

        bool IsRunning = Mathf.Abs(enemyRigidbody.linearVelocity.x) > 0.2f;
        enemyAnimator.SetBool("IsRunning", IsRunning);
    }

    void PlaySound(AudioClip soundToPlay)
    {
        audioSource.clip = soundToPlay;
        audioSource.Play();
    }

    void Move()
    {
        if (canNotMove)
        {
            enemyRigidbody.linearVelocity = Vector2.zero;
            return;
        }

        if (Vector2.Distance(transform.position, playerTransform.position) < stoppingDistance)
        {
            enemyRigidbody.linearVelocity = Vector2.zero;
            return;
        }

        float velocityX = horizontalDirection * movementSpeed;
        enemyRigidbody.linearVelocity = new Vector2(velocityX, enemyRigidbody.linearVelocity.y);

        Vector2 relativeDetectionAreaFront = (Vector2)transform.position + new Vector2(horizontalDirection * frontDetectionAreaOffset.x, frontDetectionAreaOffset.y);
        bool playerDetectedFront = Physics2D.OverlapBox(relativeDetectionAreaFront, frontDetectionAreaSize, 0, playerLayer);

        Vector2 relativeDetectionAreaRadiationSprint = (Vector2)transform.position + new Vector2(horizontalDirection * radiationDetectionSprintAreaPosition.x, radiationDetectionSprintAreaPosition.y);
        bool playerDetectedRadiationSprint = Physics2D.OverlapCircle(relativeDetectionAreaRadiationSprint, radiationCheckRadius, playerLayer);

        Vector2 relativeRadiationBackwardsSprint = (Vector2)transform.position + new Vector2(horizontalDirection * radiationBackwardsSprint.x, radiationBackwardsSprint.y);
        bool playerDetectionRadiationBackwardsSprint = Physics2D.OverlapCircle(relativeRadiationBackwardsSprint, radiationCheckRadius, playerLayer);

        if (playerDetectedFront)
        {
            if (!radiationArea.activeInHierarchy)
            {
                StartCoroutine(AttackActivation());
            }

            float playerDetectedVelocityX = horizontalDirection * detectPlayerMovementSpeed;
            enemyRigidbody.linearVelocity = new Vector2(playerDetectedVelocityX, enemyRigidbody.linearVelocity.y);
        }

        if (playerDetectedRadiationSprint && radiationArea.activeInHierarchy)
        {
            float playerDetectedRadiationVelocityX = horizontalDirection * detectPlayerMovementSpeed;
            enemyRigidbody.linearVelocity = new Vector2(playerDetectedRadiationVelocityX, enemyRigidbody.linearVelocity.y);
        }

        if (playerDetectionRadiationBackwardsSprint && radiationArea.activeInHierarchy)
        {
            float playerDetectedRadiationBackwardsVelocityX = -horizontalDirection * detectPlayerMovementSpeed;
            enemyRigidbody.linearVelocity = new Vector2(playerDetectedRadiationBackwardsVelocityX, enemyRigidbody.linearVelocity.y);
        }
    }

    void Flip()
    {
        if (canNotFlip)
        {
            enemyRigidbody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 relativeWallAndEnemyCheckPosition = (Vector2)transform.position + new Vector2(horizontalDirection * wallCheckPosition.x, wallCheckPosition.y);
        bool wallChecked = Physics2D.OverlapCircle(relativeWallAndEnemyCheckPosition, checkRadius, flipLayer);

        Vector2 relativeGroundCheckPosition = (Vector2)transform.position + new Vector2(horizontalDirection * groundCheckPosition.x, groundCheckPosition.y);
        bool groundChecked = Physics2D.OverlapCircle(relativeGroundCheckPosition, checkRadius, groundLayer);

        Vector2 relativeDetectionAreaRadiation = (Vector2)transform.position + new Vector2(horizontalDirection * radiationDetectionAreaOffset.x, radiationDetectionAreaOffset.y);
        bool playerDetectedRadiation = Physics2D.OverlapBox(relativeDetectionAreaRadiation, radiationDetectionAreaSize, 0, radiationLayerFlipLayer);

        

        if (wallChecked || !groundChecked)
        {
            horizontalDirection = -horizontalDirection;
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * horizontalDirection, transform.localScale.y);
        }

        if (playerDetectedRadiation)
        {
            if (!radiationArea.activeInHierarchy)
            {
                StartCoroutine(FlipCooldown());
                StartCoroutine(AttackActivation());
            }

            horizontalDirection = (int)Mathf.Sign(transform.position.x - FindObjectOfType<Player>().transform.position.x);
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * horizontalDirection, transform.localScale.y);
        }
    }

    void StopMovementAndFlip()
    {
        Vector2 relativeEnemyDetectionArea = (Vector2)transform.position + new Vector2(horizontalDirection * enemyDetectionAreaOffset.x, enemyDetectionAreaOffset.y);
        bool enemyDetectedPlayer = Physics2D.OverlapBox(relativeEnemyDetectionArea, enemyDetectionAreaSize, 0, enemyDetectedPlayerFlipLayer);

        if (enemyDetectedPlayer)
        {

            horizontalDirection = -horizontalDirection;
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * horizontalDirection, transform.localScale.y);

            enemyRigidbody.linearVelocity = Vector2.zero;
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

    #region Coroutines

    IEnumerator AttackActivation()
    {
        enemyAnimator.SetTrigger("Attack");
        PlaySound(attackActivationSound);
        radiationArea.SetActive(true);
        canNotMove = true;

        yield return new WaitForSeconds(1);

        canNotMove = false;
    }

    IEnumerator FlipCooldown()
    {
        canNotFlip = true;

        yield return new WaitForSeconds(1);

        canNotFlip = false;
    }

    #endregion

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere((Vector2)transform.position + wallCheckPosition, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + groundCheckPosition, checkRadius);

        Gizmos.DrawWireCube((Vector2)transform.position + frontDetectionAreaOffset, frontDetectionAreaSize);
        Gizmos.DrawWireCube((Vector2)transform.position + radiationDetectionAreaOffset, radiationDetectionAreaSize);
        Gizmos.DrawWireCube((Vector2)transform.position + enemyDetectionAreaOffset, enemyDetectionAreaSize);
        Gizmos.DrawWireSphere((Vector2)transform.position + radiationDetectionSprintAreaPosition, radiationCheckRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + radiationBackwardsSprint, radiationCheckRadius);
    }

    #endregion
}
