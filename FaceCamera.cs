using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class FaceCamera : MonoBehaviour
    {
        private Camera _cam;

        void Start()
        {
            _cam = Camera.main;
        }

        void LateUpdate()
        {
            transform.rotation = Quaternion.Euler(0f, _cam.transform.eulerAngles.y, 0f);
        }
    }
}