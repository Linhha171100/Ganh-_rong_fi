using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class volumeSetting : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider MusicSlider;

    public void SetmusicVolume()
    {
        float volume = MusicSlider.value;
        audioMixer.SetFloat("music", Mathf.Log10(volume) * 20);
    }

}
