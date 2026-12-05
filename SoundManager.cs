using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource SFX;
        [SerializeField] private AudioSource Music;
        public static SoundManager Instance;
        private AudioClip _musicClip;
        [field: SerializeField] public SoundCollection SoundCollection { get; private set; }
        private int _currentClip = 1;

        private void Start()
        {
            Instance = this;
            PlayMusicSound();
        }

        public void PlayFxSound(AudioClip clip)
        {
            SFX.PlayOneShot(clip);
        }

        private void PlayMusicSound()
        {
            Debug.Log("Music");
            Music.Play();
        }

        private void UpgradeMusicTier()
        {
            if (_currentClip == 4) return;
            _musicClip = SoundCollection.Music[_currentClip++];
            Music.clip = _musicClip;
            Music.Play();
        }

        private void OnEnable() => UpgradeManager.UpgradeClosed += UpgradeMusicTier;
        private void OnDisable() => UpgradeManager.UpgradeClosed -= UpgradeMusicTier;
    }
}