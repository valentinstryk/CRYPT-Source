using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SwayAndBob : MonoBehaviour
    {
        private Vector2 _walkInput;
        private Vector2 _lookInput;

        public float step = 0.01f;
        public float maxStepDistance = 0.06f;
        public Vector3 swayPos;

        public bool sway = true;
        public float smooth = 10f;

        void Update()
        {
            GetInput();
            Sway();
            CompositePositionRotation();
        }

        void Sway()
        {
            if (sway == false)
            {
                swayPos = Vector3.zero;
                return;
            }

            Vector3 invertLook = _lookInput * -step;
            invertLook.x = Mathf.Clamp(invertLook.x, -maxStepDistance, maxStepDistance);
            invertLook.y = Mathf.Clamp(invertLook.y, -maxStepDistance, maxStepDistance);
            swayPos = invertLook;
        }

        void CompositePositionRotation()
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, swayPos, Time.deltaTime * smooth);
        }

        private void GetInput()
        {
            _walkInput.x = Input.GetAxis("Horizontal");
            _walkInput.y = Input.GetAxis("Vertical");
            _walkInput.Normalize();
            _lookInput.x = Input.GetAxis("Mouse X");
            _lookInput.y = Input.GetAxis("Mouse Y");
        }
    }
}