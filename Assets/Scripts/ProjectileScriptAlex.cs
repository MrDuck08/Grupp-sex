using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileScriptAlex : MonoBehaviour
{
    [SerializeField] float projectileSpeed = 15f;
    [SerializeField] float timedeastroyself = 2f;

    int direction = 1;

    Rigidbody2D projectileRigidBody;

    void Start()
    {
        projectileRigidBody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        projectileRigidBody.linearVelocity = new Vector2(projectileSpeed * direction, 0);
        DestroySelf();
    }

    public void DestroySelf()
    {
        timedeastroyself -= Time.deltaTime;

        if (timedeastroyself < 0)
        {
            Destroy(gameObject);

            timedeastroyself = 3f;
        }
    }

    public void SetDirection(int newDirection)
    {
        direction = newDirection;
    }
}