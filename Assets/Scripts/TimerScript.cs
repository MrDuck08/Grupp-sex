using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerScript : MonoBehaviour
{
    [Header("Component")]
    [SerializeField] TextMeshProUGUI timerText, timerText2;

    [Header("Timer Settings")]
    [SerializeField] float currentTime;

    Player player;

    float minuteTime = 0f;

    private void Start()
    {
        player = FindObjectOfType<Player>();
    }

    void Update()
    {
        currentTime += Time.deltaTime;
        timerText.text = currentTime.ToString("00:00.00");
        timerText2.text = currentTime.ToString("00:00.00");

        minuteTime += Time.deltaTime;
        if(minuteTime > 60)
        {
            currentTime += 100;
            currentTime -= 60f;
            minuteTime = 0f;
        }
    }
}