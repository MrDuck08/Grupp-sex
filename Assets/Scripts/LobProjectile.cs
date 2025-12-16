using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LobProjectile : MonoBehaviour
{
    Rigidbody2D lobProjectileRigidbody;

    [SerializeField] float maxXVelocity;
    [SerializeField] float minXVelocity;
    [SerializeField] float maxYVelocity;
    [SerializeField] float minYVelocity;

    [SerializeField] AudioClip hitSound;
    
    void Start()
    {
        lobProjectileRigidbody = GetComponent<Rigidbody2D>();

        lobProjectileRigidbody.linearVelocity = new Vector2(Random.Range(minXVelocity, maxXVelocity), Random.Range(minYVelocity, maxYVelocity));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Player"))
        {
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }
        Destroy(gameObject);
        }
    }
}
