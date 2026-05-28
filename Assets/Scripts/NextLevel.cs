using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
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
            Debug.Log("To by³ ostatni poziom!");
            // Mo¿esz dodaæ np. ekran koñcowy lub restart
        }
    }
}
