using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public CanvasGroup fadeGroup;
    public float fadeDuration = 1f;

    private void Start()
    {
        // Startujemy od fade-in, gdy scena się załaduje
        StartCoroutine(FadeIn());
    }

    public void FadeToScene(int sceneIndex)
    {
        StartCoroutine(FadeOut(sceneIndex));
    }

    IEnumerator FadeIn()
    {
        float time = fadeDuration;
        while (time > 0)
        {
            time -= Time.deltaTime;
            fadeGroup.alpha = time / fadeDuration;
            yield return null;
        }
        fadeGroup.alpha = 0f;
    }

    IEnumerator FadeOut(int sceneIndex)
    {
        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            fadeGroup.alpha = time / fadeDuration;
            yield return null;
        }
        fadeGroup.alpha = 1f;
        SceneManager.LoadScene(sceneIndex);
    }
}
