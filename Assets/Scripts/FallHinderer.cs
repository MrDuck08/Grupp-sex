using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallHinderer : MonoBehaviour
{
    [SerializeField] GameObject loseCanvas;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
             loseCanvas.SetActive(true);
             Time.timeScale = 0f;
        }

    }
}
