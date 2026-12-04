using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource SFX;
        [SerializeField] private AudioSource Music;
        [SerializeField] private AudioSource Sounds3D;

        [SerializeField] private SoundCollection soundCollection;
        public static SoundManager Instance;
        private AudioClip musicClip;
        
        public SoundCollection SoundCollection => soundCollection;

        private int currentClip = 1;

        void Awake()
        {
            Instance = this;
            PlayMusicSound();
        }


        public void PlayFxSound(AudioClip clip)
        {
            SFX.PlayOneShot(clip);
        }

        public void PlayMusicSound()
        {
            Debug.Log("Music");
            Music.Play();
        }

        public void UpgradeMusicTier()
        {
            if (currentClip == 4) return;
            musicClip = soundCollection.Music[currentClip++];
            Music.clip = musicClip;
            Music.Play();
        }

        void OnEnable() => UpgradeManager.UpgradeClosed += UpgradeMusicTier;
        void OnDisable() => UpgradeManager.UpgradeClosed -= UpgradeMusicTier;
    }
}