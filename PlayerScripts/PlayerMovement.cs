using System;
using System.Collections;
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
        public float staminaRegenerationSpeed = 1f;
        private bool canRegenerateStamina;
        private bool energeticVampireEnabled;
        private bool _canMove = true;

        private bool _run = false;

        private Action<int> _handler;

        void Awake()
        {
            _handler = _ => GainStamina();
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
            if (!_canMove) return;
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

            else if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                isRunning = false;
                StartRegenerationDelay();
                playerSpeed = 5;
                // camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 60, 15f * Time.deltaTime);
                // hasteEffect.gameObject.SetActive(false);
            }


            if (isRunning && stamina <= 0)
            {
                //SlowlyEnableTiredEffect();
                playerSpeed = 3;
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

        void FixedUpdate()
        {
            if (isRunning && _characterController.velocity.magnitude > 0.1f)
            {
                stamina -= 0.8f;
            }


            if (!isRunning && stamina <= 100 && canRegenerateStamina)
            {
                stamina += staminaRegenerationSpeed;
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
            if (stamina <= 0) return;
            playerSpeed = 9;
            // camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 80, 15f * Time.deltaTime);
            // hasteEffect.gameObject.SetActive(true);
            isRunning = true;
        }

        void RegenerateStamina()
        {
            stamina = 100f;
        }

        IEnumerator RegenerationDelay()
        {
            canRegenerateStamina = false;
            yield return new WaitForSeconds(1.5f);
            canRegenerateStamina = true;
        }

        void GainStamina()
        {
            if (energeticVampireEnabled)
                stamina += 5;
        }

        void SwitchEnergeticVampire()
        {
            energeticVampireEnabled = !energeticVampireEnabled;
        }

        void StartRegenerationDelay()
        {
            StartCoroutine(RegenerationDelay());
        }

        void BlockMovement()
        {
            _canMove = false;
        }


        void OnEnable()
        {
            PlayerDash.PlayerDashed += StartRegenerationDelay;
            Portal.NewLevel += RegenerateStamina;
            Enemy.OnEnemyDeath += _handler;
            EnergeticVampireSO.EnableEnergeticVampire += SwitchEnergeticVampire;
            PlayerHealth.PlayerDied += BlockMovement;
        }

        void OnDisable()
        {
            PlayerDash.PlayerDashed -= StartRegenerationDelay;
            Portal.NewLevel -= RegenerateStamina;
            Enemy.OnEnemyDeath -= _handler;
            EnergeticVampireSO.EnableEnergeticVampire -= SwitchEnergeticVampire;
            PlayerHealth.PlayerDied -= BlockMovement;
        }
    }
}