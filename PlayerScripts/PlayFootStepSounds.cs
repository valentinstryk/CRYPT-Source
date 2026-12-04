using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayFootStepSounds : MonoBehaviour
    {
        public AudioSource source;
        public SoundCollection soundCollection;
        private float timer;
        private float runTimer;
        private float dripInterval = 0.8f;
        private float runDripInterval = 0.4f;

        public PlayerMovement movement;
        public bool isMoving;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
        }


        void Update()
        {
            if (!(movement._characterController.velocity.magnitude > 0.1f)) return;

            timer -= Time.deltaTime;

            if (timer <= 0 && !movement.isRunning) 
            {
                var clip = soundCollection.FootStepSounds[Random.Range(0, soundCollection.FootStepSounds.Length)];
                source.PlayOneShot(clip);
                timer = dripInterval;
            }

            if (!movement.isRunning) return;
            runTimer -= Time.deltaTime;
            if (runTimer <= 0)
            {
                var clip = soundCollection.FootStepSounds[Random.Range(0, soundCollection.FootStepSounds.Length)];
                source.PlayOneShot(clip);
                runTimer = runDripInterval;
            }
        }
    }
}