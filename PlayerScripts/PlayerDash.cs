using System;
using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerDash : MonoBehaviour
    {
        private PlayerMovement player;

        public float dashSpeed;
        public float dashTime;
        public bool hitImmune = false;
        public static event Action playerDashed;

        private void Awake()
        {
            player = GetComponent<PlayerMovement>();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt) && player.stamina >= 20 &&
                player._characterController.velocity.magnitude > 0.1f)
            {
                player.stamina -= 20;
                StartCoroutine(Dash());
            }
        }

        private IEnumerator Dash()
        {
            var startTime = Time.time;
            while (Time.time < startTime + dashTime)
            { 
                player._characterController.Move(player.move * dashSpeed * Time.deltaTime);
                hitImmune = true;
                yield return null;
            }
            hitImmune = false;
        }
    }
}