using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Referencje do elementów menu głównego
    public GameObject ImageMain;      // Tło menu głównego
    public GameObject PlayBtn;        // Przycisk Play
    public GameObject ControlsBtn;  // Przycisk Controls
    public GameObject OptionsBtn;     // Przycisk Options
    public GameObject ExitBtn;        // Przycisk Exit

    // Referencje do elementów menu opcji
    public GameObject ImageOptions;   // Tło menu opcji
    public GameObject BackButton;     // Przycisk powrotu
    public GameObject MusicSlider;    // Suwak głośności muzyki
    public GameObject MusicText;      // Suwak głośności efektów dźwiękowych

    public GameObject SoundsSlider;    // Suwak głośności muzyki
    public GameObject SoundsText;      // Suwak głośności efektów dźwiękowych


    public GameObject ControlsImage; // Tło menu sterowania
    public GameObject ControlsBackButton; // Przycisk powrotu do menu głównego z menu sterowania
    
    public void PlayGmae()
    {
        int savedLevel = PlayerPrefs.GetInt("SavedLevel", 1);  // domyślnie 1
        // Load the game scene (assuming it's named "GameScene")
        SceneManager.LoadScene(savedLevel);
    }

    public void QuitGame()
    {
        // Quit the application
        Application.Quit();
    }
    
    /// <summary>
    /// Przełącza widoczność elementów menu między głównym a opcjami
    /// </summary>
    /// <param name="showMainMenu">true = pokaż menu główne, false = pokaż opcje</param>
    public void SwitchMenu(bool showMainMenu)
    {
        // Aktywuj/dezaktywuj elementy menu głównego
        ImageMain.SetActive(showMainMenu);
        PlayBtn.SetActive(showMainMenu);
        OptionsBtn.SetActive(showMainMenu);
        ControlsBtn.SetActive(showMainMenu);
        ExitBtn.SetActive(showMainMenu);
        
        // Aktywuj/dezaktywuj elementy menu opcji (odwrotnie)
        ImageOptions.SetActive(!showMainMenu);
        BackButton.SetActive(!showMainMenu);
        MusicSlider.SetActive(!showMainMenu);
        MusicText.SetActive(!showMainMenu);
        SoundsSlider.SetActive(!showMainMenu);
        SoundsText.SetActive(!showMainMenu);
    }

    public void SwitchMenuControls(bool showMainMenu)
    {
        // Aktywuj/dezaktywuj elementy menu głównego
        ImageMain.SetActive(showMainMenu);
        PlayBtn.SetActive(showMainMenu);
        OptionsBtn.SetActive(showMainMenu);
        ControlsBtn.SetActive(showMainMenu);
        ExitBtn.SetActive(showMainMenu);
        
        // Aktywuj/dezaktywuj elementy menu opcji (odwrotnie)
        ControlsImage.SetActive(!showMainMenu);
        ControlsBackButton.SetActive(!showMainMenu);
       
    }
    
    /// <summary>
    /// Przycisk opcji - pokazuje menu opcji
    /// </summary>
    public void ShowOptions()
    {
        SwitchMenu(false); // Pokaż opcje
    }
    
    /// <summary>
    /// Przycisk powrotu - wraca do menu głównego
    /// </summary>
    public void BackToMainMenu()
    {
        SwitchMenu(true); // Pokaż menu główne
    }
}
