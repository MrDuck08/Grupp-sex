using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [SerializeField] float projectileSpeed = 7f;
    [SerializeField] float deathTimer = 5f;
    [SerializeField] LayerMask destroyLayer;

    Vector2 direction = new Vector2(1, 0);

    Rigidbody2D bossProjectileRigidBody;

    void Start()
    {
        bossProjectileRigidBody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        bossProjectileRigidBody.linearVelocity = projectileSpeed * direction;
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
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Player"))
        {
             Destroy(gameObject);
        }

    }
}