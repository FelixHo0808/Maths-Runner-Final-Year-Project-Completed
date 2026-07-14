using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider musicSlider;
    
    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        // Convert the linear slider value to a logarithmic decibel scale
        myMixer.SetFloat("music", Mathf.Log10(volume) * 20);
    }
}