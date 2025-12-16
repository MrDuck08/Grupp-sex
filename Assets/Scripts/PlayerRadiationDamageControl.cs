using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRadiationDamageControl : MonoBehaviour
{
    [Header("Radiation layer")]
    [SerializeField] LayerMask radiationLayer;

    [Header("Radiation effect visuals")]
    [SerializeField] GameObject radiationEffectCanvas;

    [Header("Radiation effect audio")]
    [SerializeField] AudioClip radiationStaticEffectAudio;

    Rigidbody2D myRigidbody;
    AudioSource audioSource;

    void Start()
    {
        radiationEffectCanvas.SetActive(false);
        myRigidbody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void PlaySound(AudioClip soundToPlay)
    {
        audioSource.clip = soundToPlay;
        audioSource.Play();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (gameObject.GetComponent<Player>() != null)
        {
            if (myRigidbody.IsTouchingLayers(radiationLayer))
            {
                radiationEffectCanvas.SetActive(true);
                PlaySound(radiationStaticEffectAudio);
                GetComponent<Player>().ApplyRadiation();
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!myRigidbody.IsTouchingLayers(radiationLayer))
        {
            audioSource.Stop();
            radiationEffectCanvas.SetActive(false);
            GetComponent<Player>().StopRadiation();
        }
    }
}
