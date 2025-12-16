using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSceneAfterIntro : MonoBehaviour
{
    [SerializeField] float timeToNextScene = 15;

    private void Start()
    {
        StartCoroutine(ChangeScene());
    }

    IEnumerator ChangeScene()
    {
        yield return new WaitForSeconds(timeToNextScene);

        ChangeScene(1);
    }

    private void ChangeScene(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }
}
