using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] GameObject goaleffect;
    [SerializeField] GameObject goalChange;
    [SerializeField] float winTime = 0.5f;

    [SerializeField] GameObject playerUICanvas;
    [SerializeField] GameObject winScene;

    SceneLoader sceneLoader;

    void Start()
    {
        sceneLoader = FindObjectOfType<SceneLoader>();
        winScene.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            StartCoroutine(WinRutin());
        }
    }

    IEnumerator WinRutin()
    {
        Instantiate(goaleffect, transform.position, Quaternion.identity);
        Instantiate(goalChange, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(winTime);
        playerUICanvas.SetActive(false);
        winScene.SetActive(true);
        Time.timeScale = 0;
    }
}
