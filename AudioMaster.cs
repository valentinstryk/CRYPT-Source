using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


namespace DungeonMaster.Scripts
{
    public class AudioMaster : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider generalSlider;

        [SerializeField] private TextMeshProUGUI musicText;
        [SerializeField] private TextMeshProUGUI sfxText;
        [SerializeField] private TextMeshProUGUI generalText;

       private void Start()
        {
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
            generalSlider.onValueChanged.AddListener(SetGeneralVolume);
        }

        private void SetMusicVolume(float value)
        {
            mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
            musicText.text = (value * 100).ToString();
        }

        private void SetSfxVolume(float value)
        {
            mixer.SetFloat("SfxVolume", Mathf.Log10(value) * 20);
            sfxText.text = (value * 100).ToString();
        }

       private void SetGeneralVolume(float value)
        {
            mixer.SetFloat("GeneralVolume", Mathf.Log10(value) * 20);
            generalText.text = (value * 100).ToString();
        }
    }
}