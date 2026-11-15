using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayFootStepSounds : MonoBehaviour
    {
        public AudioSource playerSource;
        public AudioClip[] clips;

        public PlayerMovement movement;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
        }


        void Update()
        {
        }
    }
}