using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


namespace DungeonMaster.Scripts
{
    public class AudioMaster : MonoBehaviour
    {
        public AudioMixer mixer;
        public Slider musicSlider;
        public Slider sfxSlider;
        public Slider generalSlider;
        
        public TextMeshProUGUI musicText;
        public TextMeshProUGUI sfxText;
        public TextMeshProUGUI generalText;

        void Start()
        {
            
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
            generalSlider.onValueChanged.AddListener(SetGeneralVolume);
            
        }

        void SetMusicVolume(float value)
        {
            mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
            musicText.text = (value*100).ToString();
        }

        void SetSfxVolume(float value)
        {
            mixer.SetFloat("SfxVolume", Mathf.Log10(value) * 20);
            sfxText.text = (value * 100).ToString();
        }

        void SetGeneralVolume(float value)
        {
            mixer.SetFloat("GeneralVolume", Mathf.Log10(value) * 20);
            generalText.text = (value*100).ToString();
        }
    }
}