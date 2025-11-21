using System.Collections;
using UnityEngine;

public class ObjectFader : MonoBehaviour
{
    public float fadeDuration = 1.0f; // Duration of the fade in seconds
    public bool isFadingIn { get; private set; } = false; // Flag to check if the object is currently fading in

    private Renderer objectRenderer;

    void Awake()
    {
        isFadingIn = false;
        objectRenderer = GetComponent<Renderer>();
    }

    public void FadeIn(float time)
    {
        isFadingIn = true;
        fadeDuration = time;
        StartCoroutine(Fade(0, 1)); // Fade from transparent to opaque
    }

    public void FadeOut(float time)
    {
        fadeDuration = time/2;
        StartCoroutine(WaitForFadeOut(time/2)); // Keep the object visible for half the fade duration before starting to fade out
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float timer = 0f;
        Color materialColor = objectRenderer.material.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            objectRenderer.material.color = new Color(materialColor.r, materialColor.g, materialColor.b, currentAlpha);
            yield return null; // Wait for the next frame
        }

        // Ensure the final alpha value is set precisely
        objectRenderer.material.color = new Color(materialColor.r, materialColor.g, materialColor.b, endAlpha);

        isFadingIn = false;
    }

    private IEnumerator WaitForFadeOut(float time)
    {
        yield return new WaitForSeconds(time/2);
        StartCoroutine(Fade(1, 0)); // Fade from opaque to transparent
    }
}