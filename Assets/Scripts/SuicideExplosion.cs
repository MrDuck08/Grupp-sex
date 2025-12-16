using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuicideExplosion : MonoBehaviour
{
    Transform player;
    [SerializeField] Vector2 explosionCircleOffset;
    [SerializeField] float explosionRadius;
    [SerializeField] LayerMask flipLayer;


    void Start()
    {
        player = FindObjectOfType<Player>().transform;

        CheckForPlayer();
    }

    void CheckForPlayer()
    {
        Vector2 relativeExplosionArea = (Vector2)transform.position + explosionCircleOffset;

        float distanceToPlayer = Vector2.Distance(relativeExplosionArea, player.position);
        if (distanceToPlayer > explosionRadius)
        {
            return;
        }

        Vector2 raycastDirection = (Vector2)player.position - relativeExplosionArea;

        bool playerObstructed = Physics2D.Raycast(relativeExplosionArea, raycastDirection.normalized, distanceToPlayer, flipLayer);

        if (!playerObstructed)
        {
            player.GetComponent<Player>().TakeExplosionDamage();
        }
    }
}
