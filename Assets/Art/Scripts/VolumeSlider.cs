using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private const string VolumeKey = "MasterVolume";

    private void Awake()
    {
        if (slider == null) slider = GetComponent<Slider>();

        float saved = PlayerPrefs.GetFloat(VolumeKey, 1f);
        slider.value = saved;

        AudioListener.volume = saved;

        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat(VolumeKey, v);
        PlayerPrefs.Save();
    }
}