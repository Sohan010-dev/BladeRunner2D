using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeIn : MonoBehaviour
{
    public float fadeDuration = 1.5f;
    private Image fadeImage;

    void Start()
    {
        fadeImage = GetComponent<Image>();
        StartCoroutine(DoFadeIn());
    }

    IEnumerator DoFadeIn()
    {
        Color color = fadeImage.color;
        color.a = 1f;
        fadeImage.color = color;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a =Mathf.Clamp01(1f - (elapsed / fadeDuration));
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;
        gameObject.SetActive(false);
    }
}