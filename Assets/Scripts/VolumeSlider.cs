using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider volumeSlider;

    private void Start()
    {
        // Ustaw slider na aktualną wartość
        float volume;
        if (AudioManager.Instance.audioMixer.GetFloat("Volume", out volume))
        {
            volumeSlider.value = Mathf.Pow(10, volume / 20); // dB → linear
        }

        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        AudioManager.Instance.SetVolume(value); // wywołuje metodę z AudioManager
    }
}
