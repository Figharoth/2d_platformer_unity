using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundsSlider : MonoBehaviour
{
    public Slider volumeSlider;

    private void Start()
    {
        // Ustaw slider na aktualną wartość
        float volume;
        if (AudioManager.Instance.audioMixer.GetFloat("Sounds", out volume))
        {
            volumeSlider.value = Mathf.Pow(10, volume / 20); // dB → linear
        }

        volumeSlider.onValueChanged.AddListener(SetSounds);
    }

    public void SetSounds(float value)
    {
        AudioManager.Instance.SetSounds(value); // wywołuje metodę z AudioManager
    }
}
