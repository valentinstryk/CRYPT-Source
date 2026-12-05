using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SwayAndBob : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.1f;
        [SerializeField] private float frequency = 5f;
        private Vector3 _startPos;
        private PlayerMovement _playerMovement;


        private void Start()
        {
            _startPos = transform.localPosition;
            _playerMovement = FindFirstObjectByType<PlayerMovement>();
        }

        private void FixedUpdate()
        {
            if (_playerMovement.CharacterController.velocity.magnitude > 0.1f)
            {
                amplitude = 0.01f;
                frequency = 6f;
                PlayMotion();
            }

            if (_playerMovement.isRunning)
            {
                amplitude = 0.02f;
                frequency = 8f;
                PlayMotion();
            }

            if (_playerMovement.CharacterController.velocity.magnitude < 0.1f)
            {
                ResetMotion();
            }
        }

        private void PlayMotion()
        {
            transform.localPosition = Motion();
            ResetMotion();
        }

        private Vector3 Motion()
        {
            Vector3 pos = Vector3.zero;
            pos.y = Mathf.Sin(Time.time * frequency) * amplitude;
            pos.x = Mathf.Cos(Time.time * frequency / 1.5f) * amplitude * 1.5f;
            return pos;
        }

        private void ResetMotion()
        {
            if (transform.position == _startPos) return;
            transform.localPosition = Vector3.Lerp(transform.localPosition, _startPos, Time.deltaTime * 1f);
        }
    }
}