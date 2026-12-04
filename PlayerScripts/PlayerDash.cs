using System;
using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerDash : MonoBehaviour
    {
        private PlayerMovement player;

        [SerializeField] private float dashSpeed;
        [SerializeField] private float dashTime;
        [SerializeField] private bool hitImmune = false;
        public static event Action PlayerDashed;

        private void Awake()
        {
            player = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt) && player.stamina >= 20 &&
                player._characterController.velocity.magnitude > 0.1f)
            {
                player.stamina -= 20;
                SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.DashSound);
                StartCoroutine(Dash());
            }
        }

        private IEnumerator Dash()
        {
            var startTime = Time.time;
            PlayerDashed?.Invoke();
            while (Time.time < startTime + dashTime)
            {
                player._characterController.Move(player.move * (dashSpeed * Time.deltaTime));
                yield return null;
            }
        }
    }
}