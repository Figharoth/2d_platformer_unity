using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement; // Added for scene management

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer audioMixer;
    [Header("==========Audio Sources==========")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("==========Audio Clips==========")]
    public AudioClip backround;
    public AudioClip menu;
    public AudioClip death;
    public AudioClip shoot;
    public AudioClip damage;
    public AudioClip jump;
    public AudioClip reload;

    public AudioClip skeletonDeath;
    public AudioClip skeletonHit;

    public AudioClip lizardHit;
    public AudioClip lziardDeath;
    public AudioClip lizardShoot; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep object between scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Register for scene load events
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        // Set initial music based on current scene
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        PlayMusicForScene(currentSceneIndex);
    }

    // Called when a new scene is loaded
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Switch music based on scene index
        PlayMusicForScene(scene.buildIndex);
    }

    // Play appropriate music for the given scene
    void PlayMusicForScene(int sceneIndex)
    {
        // Stop current music
        musicSource.Stop();

        // Set and play appropriate clip
        if (sceneIndex == 0) // Menu scene
        {
            musicSource.clip = menu;
        }
        else // Gameplay scenes
        {
            musicSource.clip = backround;
        }

        // Set common parameters and play
        musicSource.loop = true;
        musicSource.volume = 0.1f;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void SetVolume(float volume) // volume range 0.0001 to 1.0
    {
        float db = Mathf.Log10(volume) * 20; // linear → dB conversion
        audioMixer.SetFloat("Volume", db);
    }

    public void SetSounds(float volume) // volume range 0.0001 to 1.0
    {
        float db = Mathf.Log10(volume) * 20; // linear → dB conversion
        audioMixer.SetFloat("Sounds", db);
    }

    private void OnDestroy()
    {
        // Unregister event when object is destroyed
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
