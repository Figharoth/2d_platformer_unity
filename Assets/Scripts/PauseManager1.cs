using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager1 : MonoBehaviour
{
    public GameObject pauseMenuUI; // przypisz panel menu pauzy
    public GameObject darkOverlay; // przypisz obiekt z czarnym tłem używanym do zaciemnienia gry
    [Range(0, 1)]
    public float overlayOpacity = 0.7f; // przezroczystość nakładki (0 = w pełni przezroczysta, 1 = całkowicie nieprzezroczysta)
    private bool isPaused = false;
    private CanvasGroup overlayCanvasGroup;

    void Start()
    {
        // Sprawdź czy mamy overlay
        if (darkOverlay != null)
        {
            // Próbuj pobrać komponent CanvasGroup
            overlayCanvasGroup = darkOverlay.GetComponent<CanvasGroup>();
            if (overlayCanvasGroup == null)
            {
                // Jeśli nie ma, dodaj komponent
                overlayCanvasGroup = darkOverlay.AddComponent<CanvasGroup>();
            }
            // Upewnij się, że overlay jest wyłączony na starcie
            darkOverlay.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Dark overlay nie został przypisany do PauseManager1. Zaciemnienie nie będzie działać.");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Resume()
    {
        // Wyłącz menu pauzy
        pauseMenuUI.SetActive(false);
        
        // Wyłącz ciemne tło
        if (darkOverlay != null)
        {
            darkOverlay.SetActive(false);
        }
        
        // Wznów czas gry
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void ToMainMenu()
    {
        // Przywróć normalny czas gry przed zmianą sceny
        Time.timeScale = 1f;
        // Załaduj scenę menu głównego (zakładając, że jest to scena 0)
        SceneManager.LoadScene(0);
    }

    public void Pause()
    {
        // Włącz menu pauzy
        pauseMenuUI.SetActive(true);
        
        // Włącz ciemne tło
        if (darkOverlay != null)
        {
            darkOverlay.SetActive(true);
            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.alpha = overlayOpacity;
            }
        }
        
        // Zatrzymaj czas gry
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void QuitGame()
    {
        // Jeśli chcesz dodać wyjście z gry
        Debug.Log("Quitting game...");
        Application.Quit();
    }
    
    /// <summary>
    /// Restartuje bieżący poziom gry
    /// </summary>
    public void RestartLevel()
    {
        // Przywróć normalny czas gry przed restartem
        Time.timeScale = 1f;
        
        // Pobierz indeks aktualnej sceny
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        // Załaduj ponownie tę samą scenę
        SceneManager.LoadScene(currentSceneIndex);
        
        // Zaznacz, że nie jesteśmy już w pauzie
        isPaused = false;
        
        Debug.Log("Restarting level...");
    }

    public void ResetProgress()
    {
        // Przywróć normalny czas gry przed restartem
        Time.timeScale = 1f;

        // Załaduj ponownie tę samą scenę
        SceneManager.LoadScene(1);

        // Zaznacz, że nie jesteśmy już w pauzie
        isPaused = false;

        PlayerPrefs.DeleteKey("SavedLevel");

        Debug.Log("Restarting level...");
    }


    public void GoToMainMenu()
    {
        // Przywróć normalny czas gry przed restartem
        Time.timeScale = 1f;

        // Załaduj ponownie tę samą scenę
        SceneManager.LoadScene(0);

        // Zaznacz, że nie jesteśmy już w pauzie
        isPaused = false;

        PlayerPrefs.DeleteKey("SavedLevel");

        Debug.Log("Restarting level...");
    }
}
