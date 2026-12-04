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

        [SerializeField] private CharacterController player;
        
         
        

        void Awake()
        {
            _startPos = playerCamera.localPosition;
        }

        void FixedUpdate()
        {
            if (!isEnabled) return;
            CheckMotion();
            ResetMotion();
        }

        Vector3 FootStepMotion()
        {
            Vector3 pos = Vector3.zero;
            pos.y = Mathf.Sin(Time.time * frequency) * amplitude;
            pos.x = Mathf.Cos(Time.time * frequency / 2) * amplitude * 2;
            return pos; 
        }

        void CheckMotion()
        {
            if (!PlayerMovement.Instance.isRunning) return;
            PlayMotion(FootStepMotion());
        }

        void PlayMotion(Vector3 motion)
        {
            playerCamera.localPosition += motion;
        }

        void ResetMotion()
        {
            if(transform.localPosition == _startPos) return;
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, _startPos, Time.deltaTime * 1f);
        }
        

    }
}