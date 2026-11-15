using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerCam : MonoBehaviour
    {
        public float sensX;
        public float sensY;
        public Transform playerOrientation;
        public float xRotation;
        public float yRotation;


        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
        }

        void Update()
        {
            var camX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
            var camY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;
            yRotation += camX;
            xRotation -= camY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
            playerOrientation.rotation = Quaternion.Euler(0, yRotation, 0);
            
        }
    }
}