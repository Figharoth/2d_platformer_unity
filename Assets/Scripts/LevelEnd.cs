using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{

    public SceneFader fader;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("bagno");
            // Załaduj następną scenę w kolejności
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                fader.FadeToScene(nextSceneIndex);
                PlayerPrefs.SetInt("SavedLevel", nextSceneIndex);
                PlayerPrefs.Save();
            }
            else
            {
                Debug.Log("To był ostatni poziom!");
                // Możesz dodać np. ekran końcowy lub restart
            }
        }
    }
}
