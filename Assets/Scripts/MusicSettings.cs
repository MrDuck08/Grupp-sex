using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSettings : MonoBehaviour
{
    [SerializeField] GameObject music;

    bool musicPlaying = true;

    public void musciOnAndOf()
    {
        if (!musicPlaying)
        {
            music.SetActive(true);
            musicPlaying = true;

            return;
        }
        music.SetActive(false);
        musicPlaying = false;
    }
}
