using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource sourceFxObject;
        public static SoundManager Instance;

        void Awake()
        {
            Instance = this;
        }


        public void PlayFxSound(AudioClip clip, float volume)
        {
            StartCoroutine(PlaySfxCoroutine(clip, volume));
        }


        IEnumerator PlaySfxCoroutine(AudioClip clip, float volume)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.volume = volume;
            source.Play();
            yield return new WaitForSeconds(clip.length);
            Destroy(source);
        }
    }
}