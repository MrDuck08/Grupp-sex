using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    [SerializeField] float shakeMagnitude = 0.7f;
    [SerializeField] Transform target;

    private float shakeDuration = 0f;
    Vector3 initialPosition;

    private void Start()
    {
        initialPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);

        if (shakeDuration > 0)
        {
            transform.position += new Vector3(Random.Range(-shakeMagnitude, shakeMagnitude), Random.Range(-shakeMagnitude, shakeMagnitude), 0);
            shakeDuration -= Time.deltaTime;
        }
    }

    public void TriggerShake(float duration)
    {
        shakeDuration = duration;
    }
}
