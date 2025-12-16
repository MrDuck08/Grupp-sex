using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText, scoreText2;

    int score = 0;


    private void Start()
    {
        scoreText.text = score.ToString() + "p";
        scoreText2.text = score.ToString() + "p";
    }

    public void AddScore(int scoreToAdd)
    {
        score += scoreToAdd;

        scoreText.text = score.ToString() + "p";
        scoreText2.text = score.ToString() + "p";
    }

    public void ResetScore()
    {
        score = 0;

        scoreText.text = score.ToString() + "p";
        scoreText2.text = score.ToString() + "p";
    }
}
