using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CutsceneController2D : MonoBehaviour
{
    public Transform player;
    public Transform teleportPoint; // punkt przy konsoli
    public MonoBehaviour playerControlScript; // np. PlayerMovement

    public Canvas dialogCanvas;
    public TMP_Text dialogText;

    public string nextSceneName = "NextLevel";

    private bool isDialogActive = false;

    void Start()
    {
        dialogCanvas.gameObject.SetActive(false);
    }

    public void StartCutscene()
    {
        // 1. Wy³¹cz sterowanie
        if (playerControlScript != null)
            playerControlScript.enabled = false;

        // 2. Teleportuj gracza
        player.position = teleportPoint.position;

        // 3. Poka¿ dialog
        ShowDialog();
    }

    void ShowDialog()
    {
        dialogCanvas.gameObject.SetActive(true);
        dialogText.text = "Nareszcie jestem w stanie zakoñczyæ to wszystko. Ten przycisk powinien uruchomiæ sekwencjê wysadzenia placówki. Bêdê mieæ czas na ucieczkê.";
        isDialogActive = true;
    }

    void Update()
    {
        // Czekaj na klikniêcie, by zakoñczyæ dialog i przejœæ dalej
        if (isDialogActive && Input.GetKeyDown(KeyCode.Space))
        {
            isDialogActive = false;
            dialogCanvas.gameObject.SetActive(false);

            LoadNextScene();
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
            Debug.Log("To by³ ostatni poziom!");
            // Mo¿esz dodaæ np. ekran koñcowy lub restart
        }
    }
}