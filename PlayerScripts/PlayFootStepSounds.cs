using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayFootStepSounds : MonoBehaviour
    {
        private AudioSource _source;
        private float _timer;
        private float _runTimer;
        [SerializeField] private float dripInterval = 0.8f;
        [SerializeField] private float runDripInterval = 0.4f;

        private PlayerMovement _movement;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _movement = GetComponent<PlayerMovement>();
        }


        private void Update()
        {
            if (!(_movement.CharacterController.velocity.magnitude > 0.1f)) return;

            _timer -= Time.deltaTime;

            if (_timer <= 0 && !_movement.isRunning)
            {
                var clip = SoundManager.Instance.SoundCollection.FootStepSounds[
                    Random.Range(0, SoundManager.Instance.SoundCollection.FootStepSounds.Length)];
                _source.PlayOneShot(clip);
                _timer = dripInterval;
            }

            if (!_movement.isRunning) return;
            _runTimer -= Time.deltaTime;
            if (_runTimer <= 0)
            {
                var clip = SoundManager.Instance.SoundCollection.FootStepSounds[
                    Random.Range(0, SoundManager.Instance.SoundCollection.FootStepSounds.Length)];
                _source.PlayOneShot(clip);
                _runTimer = runDripInterval;
            }
        }
    }
}