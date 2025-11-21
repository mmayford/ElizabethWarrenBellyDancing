using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public bool start = false;
    public AnimationCurve animationCurve;
    public float duration = 1f;

    // Update is called once per frame
    void Update()
    {
        if (start)
        {
            start = false;
            StartCoroutine(Shaking());
        }
    }

    IEnumerator Shaking()
    {
        Vector3 originalPosition = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float strength = animationCurve.Evaluate(elapsed / duration);
            transform.position = originalPosition + Random.insideUnitSphere * strength;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition; // Reset position after shaking
    }
}
