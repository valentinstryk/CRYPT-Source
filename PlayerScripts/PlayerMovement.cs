using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerMovement : MonoBehaviour
    

    {
        [SerializeField] private int playerSpeed;
        private float _inputX;
        private float _inputZ;
        public CharacterController _characterController;
        public Transform playerOrientation;
        public float stamina = 100f;
        public bool canResumeStamina = true;
        public Camera camera;
        private Vector3 cameraForward;
        private Vector3 cameraRight;
        public Image hasteEffect;
        public bool isRunning;
        public static PlayerMovement Instance;
        public SoundCollection soundCollection;
        public Image tiredEffect;
        public Vector3 move;
        public TextMeshProUGUI text;
        public Slider staminaSlider;
        public PlayerDash dash;
        private float playerStartPos;
        public float staminaRegenerationSpeed = 0.3f;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            playerStartPos = transform.position.y;
            isRunning = false;
            _characterController = GetComponent<CharacterController>();
        }

        void Update()
        {
            _inputX = Input.GetAxis("Horizontal");
            _inputZ = Input.GetAxis("Vertical");

            cameraForward = Camera.main.transform.forward;
            cameraRight = Camera.main.transform.right;


            cameraForward.y = 0;
            cameraRight.y = 0;

            cameraForward.Normalize();
            cameraRight.Normalize();

            if (Input.GetKey(KeyCode.LeftShift) && !(stamina <= 0) && _characterController.velocity.magnitude > 0.1f)
            {
                Sprint();
            }

            if (isRunning && stamina <= 0)
            {
                SlowlyEnableTiredEffect();
                playerSpeed = 3;
            }

            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                SlowlyDisableTiredEffect();
                playerSpeed = 5;
                camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 60, 15f * Time.deltaTime);
                hasteEffect.gameObject.SetActive(false);
                isRunning = false;
            }

            if (!isRunning && stamina <= 100)
            {
                stamina += 0.1f;
            }

            move = cameraRight * _inputX + cameraForward * _inputZ;
            _characterController.Move(move * (playerSpeed * Time.deltaTime));

            staminaSlider.value = stamina;
            text.text = staminaSlider.value.ToString();

            if (!_characterController.isGrounded)
            {
                transform.position = new Vector3(transform.position.x, playerStartPos, transform.position.z);
            }
        }

        void SlowlyEnableTiredEffect()
        {
            Color color = tiredEffect.color;
            Color colorB = hasteEffect.color;
            stamina = Mathf.Clamp(stamina, 0f, 100f);
            color.a = Mathf.InverseLerp(100f, 0f, stamina) * 0.8f;
            colorB.a = Mathf.InverseLerp(0f, 100f, stamina);
            tiredEffect.color = color;
            hasteEffect.color = colorB;
        }

        void SlowlyDisableTiredEffect()
        {
            Color color = tiredEffect.color;
            color.a -= 5;
            tiredEffect.color = color;
        }

        void Sprint()
        {
            
            SlowlyEnableTiredEffect();
            if (stamina <= 0) return;
            stamina -= staminaRegenerationSpeed;
            playerSpeed = 9;
            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 80, 15f * Time.deltaTime);
            hasteEffect.gameObject.SetActive(true);
            isRunning = true;
        }

        void RegenerateStamina()
        {
            stamina = 100f;
        }

        void OnEnable() => Portal.NewLevel += RegenerateStamina;
        void OnDisable() => Portal.NewLevel -= RegenerateStamina;
    }
}