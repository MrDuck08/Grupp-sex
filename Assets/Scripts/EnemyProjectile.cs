using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] float projectileSpeed = 7f;
    [SerializeField] float deathTimer = 5f;
    [SerializeField] LayerMask destroyLayer;

    Vector2 direction = new Vector2(1, 0);

    Rigidbody2D enemyProjectileRigidBody;

    void Awake()
    {
        enemyProjectileRigidBody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        enemyProjectileRigidBody.linearVelocity = projectileSpeed * direction;
        deathTimer -= Time.deltaTime;

        if (deathTimer <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void SetHorizontalDirection(int newDirection)
    {
        direction = new Vector2(newDirection, 0);
    }

    public void SetFreeDirection(Vector2 newDirection)
    {
        direction = newDirection;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (enemyProjectileRigidBody.IsTouchingLayers(destroyLayer)) 
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (enemyProjectileRigidBody.IsTouchingLayers(destroyLayer)) 
        { 
            Destroy(gameObject); 
        }
    }
}