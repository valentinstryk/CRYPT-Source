using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerCam : MonoBehaviour
    {
        [SerializeField] private float sensX;
        [SerializeField] private float sensY;
        [SerializeField] private Transform playerOrientation;
        [SerializeField] private float xRotation;
        [SerializeField] private float yRotation;
        [SerializeField] private bool _canRotate = true;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (!_canRotate) return;
            var camX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
            var camY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;
            yRotation += camX;
            xRotation -= camY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
            playerOrientation.rotation = Quaternion.Euler(0, yRotation, 0);
        }

        private void BlockRotate()
        {
            _canRotate = false;
        }

        private void OnEnable() => PlayerHealth.PlayerDied += BlockRotate;
        private void OnDisable() => PlayerHealth.PlayerDied -= BlockRotate;
    }
}