using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private Transform playerCamera;
        [SerializeField] private Transform cameraHolder;

        public bool isEnabled = false;

        [SerializeField] private float amplitude;
        [SerializeField] private float frequency;

        private Vector3 _startPos;

        private CharacterController _characterController;


      private  void Awake()
        {
            _characterController = FindFirstObjectByType<CharacterController>();
            _startPos = playerCamera.localPosition;
        }

        private void FixedUpdate()
        {
            if (!isEnabled) return;
            CheckMotion();
            ResetMotion();
        }

        private Vector3 FootStepMotion()
        {
            Vector3 pos = Vector3.zero;
            pos.y = Mathf.Sin(Time.time * frequency) * amplitude;
            pos.x = Mathf.Cos(Time.time * frequency / 2) * amplitude * 2;
            return pos;
        }

       private void CheckMotion()
        {
            if (!(_characterController.velocity.magnitude > 6f)) return;
            PlayMotion(FootStepMotion());
        }

        private void PlayMotion(Vector3 motion)
        {
            playerCamera.localPosition += motion;
        }

        private void ResetMotion()
        {
            if (transform.localPosition == _startPos) return;
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, _startPos, Time.deltaTime * 1f);
        }
    }
}