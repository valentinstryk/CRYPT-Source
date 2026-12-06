using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerDash : MonoBehaviour
    {
        [SerializeField] private float dashSpeed;
        [SerializeField] private float dashTime;
            //  [SerializeField] private bool hitImmune = false;
        [field: SerializeField] public float DashCost { get; private set; }

        [SerializeField]
        private PlayerController controller;
        [CanBeNull] public static event Action<float> PlayerDashed;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt) &&
                controller.Movement.CharacterController.velocity.magnitude > 0.1f &&
                controller.Movement.Stamina > DashCost)
            {
                SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.DashSound);
                StartCoroutine(Dash());
            }
        }

        private IEnumerator Dash()
        {
            var startTime = Time.time;
            PlayerDashed?.Invoke(DashCost);
            while (Time.time < startTime + dashTime)
            {
                controller.Movement.CharacterController.Move(controller.Movement.Move * (dashSpeed * Time.deltaTime));
                yield return null;
            }
        }
    }
}