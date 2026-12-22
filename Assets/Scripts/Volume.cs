using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Is responsible for the 
/// sound adjustment in the menus.
/// </summary>
public class Volume : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;

    void Start()
    {
        //Will set the slider value, to the value
        //of the current audiovolume
        volumeSlider.value = AudioListener.volume;

        //Adds a listener, to deal with volume changes
        volumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    /// <summary>
    /// Will initialize if volume is changed.
    /// Will update the value from the slider,
    /// to the audio volume.
    /// </summary>
    /// <param name="value">Value for the Volume</param>
    void ChangeVolume(float value)
    {
        AudioListener.volume = value;
    }
}
