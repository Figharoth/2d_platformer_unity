using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class TimeDialogPlayer : MonoBehaviour
{

    public PlayerMovement player;    // przypisz obiekt gracza w Inspectorze
    public float shootTime = 3.0f;     // czas w sekundach, kiedy ma strzelić

    private bool hasShot = false;
    private float timer = 0f;
    [System.Serializable]
    public class TimedLine
    {
        public float time; // W sekundach od startu sceny
        [TextArea]
        public string text;
    }

    public List<TimedLine> lines;
    public TextMeshProUGUI dialogueText;
    public float typingSpeed = 0.05f;

    private int currentIndex = 0;
    private Coroutine typingCoroutine;

    public int sceneOnEnd = 1;

    void Start()
    {
        dialogueText.text = "";
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 30)
        {
            Console.WriteLine("Czas minął, przechodzę do następnej sceny.");
            LoadNextScene();
            return;
        }

        if (timer >= shootTime && !hasShot)
        {
            player.Shoot(); // zakładamy, że metoda Shoot() jest publiczna
            hasShot = true;
        }

        if (currentIndex >= lines.Count)
            return;

        

        if (timer >= lines[currentIndex].time)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            typingCoroutine = StartCoroutine(TypeText(lines[currentIndex].text));
            currentIndex++;
        }
    }

    IEnumerator TypeText(string text)
    {
        dialogueText.text = "";

        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            PlayerPrefs.SetInt("SavedLevel", nextSceneIndex);
            PlayerPrefs.Save();
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("To był ostatni poziom!");
            // Możesz dodać np. ekran końcowy lub restart
        }
    }
}

