using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SwayAndBob : MonoBehaviour
    {
        float amplitude = 0.1f;
        float frequency = 5f;
        public Vector3 startPos;
        public PlayerMovement playerMovement;


        void Start()
        {
            startPos = transform.localPosition;
        }

        void FixedUpdate()
        {
            if (playerMovement._characterController.velocity.magnitude > 0.1f)
            {
                amplitude = 0.01f;
                frequency = 6f;
                PlayMotion();
            }

            if (playerMovement.isRunning)
            {
                amplitude = 0.02f;
                frequency = 8f;
                PlayMotion();
            }

            if (playerMovement._characterController.velocity.magnitude < 0.1f)
            {
                ResetMotion();
            }
        }

        void PlayMotion()
        {
            transform.localPosition = Motion();
            ResetMotion();
        }

        Vector3 Motion()
        {
            Vector3 pos = Vector3.zero;
            pos.y = Mathf.Sin(Time.time * frequency) * amplitude;
            pos.x = Mathf.Cos(Time.time * frequency / 1.5f) * amplitude * 1.5f;
            return pos;
        }

        void ResetMotion()
        {
            if (transform.position == startPos) return;
            transform.localPosition = Vector3.Lerp(transform.localPosition, startPos, Time.deltaTime * 1f);
        }
    }
}