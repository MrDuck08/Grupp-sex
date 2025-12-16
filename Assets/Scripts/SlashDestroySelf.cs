using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlashDestroySelf : MonoBehaviour
{
    [SerializeField] float timeToSlashDestroy = 0.30f;

    [SerializeField] float slashSpeed = 30f;
    [SerializeField] float slashScale = 2;

    float xSpeed;

    Player player;

    Rigidbody2D slashRigidbody;

    private void Start()
    {
        slashRigidbody = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<Player>();

        xSpeed = player.transform.localScale.x * slashSpeed;
        transform.localScale = new Vector2((player.transform.localScale.x * slashScale), 1 * slashScale);

    }

    void FixedUpdate()
    {
        DestroySlash();
    }

    private void Update()
    {
        slashRigidbody.linearVelocity = new Vector2 (xSpeed, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }

    public void DestroySlash()
    {
        timeToSlashDestroy -= Time.deltaTime;

        if (timeToSlashDestroy < 0)
        {
            Destroy(gameObject);

            timeToSlashDestroy = 3f;
        }
    }
}
