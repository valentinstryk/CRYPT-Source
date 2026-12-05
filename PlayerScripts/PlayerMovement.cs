using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerMovement : MonoBehaviour

    {
        [Header("Input")]
        private float _inputX;
        private float _inputZ;
        private Vector3 _cameraForward;
        private Vector3 _cameraRight;

        [Header("Movement")]
        private float _stamina;
        [field: SerializeField] public float MaxStamina { get; private set; }
        public Vector3 Move { get; private set; }
        [SerializeField] private int playerSpeed;
        public CharacterController CharacterController { get; private set; }
        public float staminaRegenerationSpeed;
        private float _playerStartPos;

        [Header("Conditions")]
        public bool isRunning;
        private bool _canRegenerateStamina;
        private bool _canMove = true;
        [SerializeField] private bool energeticVampireEnabled;


        private Action<int> _handler;

        private void Awake()
        {
            _stamina = MaxStamina;
            _handler = _ => GainStamina();
        }

        private void Start()
        {
            _playerStartPos = transform.position.y;
            isRunning = false;
            CharacterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (!_canMove) return;
            _inputX = Input.GetAxis("Horizontal");
            _inputZ = Input.GetAxis("Vertical");

            _cameraForward = Camera.main.transform.forward;
            _cameraRight = Camera.main.transform.right;
            
            _cameraForward.y = 0;
            _cameraRight.y = 0;

            _cameraForward.Normalize();
            _cameraRight.Normalize();

            if (Input.GetKey(KeyCode.LeftShift) && !(_stamina <= 0) && CharacterController.velocity.magnitude > 0.1f)
            {
                Sprint();
            }

            else if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                isRunning = false;
                StartCoroutine(RegenerationDelay());
                playerSpeed = 5;
                // camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 60, 15f * Time.deltaTime);
                // hasteEffect.gameObject.SetActive(false);
            }


            if (isRunning && _stamina <= 0)
            {
                //SlowlyEnableTiredEffect();
                playerSpeed = 3;
            }


            Move = _cameraRight * _inputX + _cameraForward * _inputZ;
            CharacterController.Move(Move * (playerSpeed * Time.deltaTime));


            if (!CharacterController.isGrounded)
            {
                transform.position = new Vector3(transform.position.x, _playerStartPos, transform.position.z);
            }

            GameUIManager.Instance.UpdatePlayerStamina(_stamina);
        }

        private void FixedUpdate()
        {
            if (isRunning && CharacterController.velocity.magnitude > 0.1f)
            {
                _stamina -= 0.8f;
            }


            if (!isRunning && _stamina <= 100 && _canRegenerateStamina)
            {
                _stamina += staminaRegenerationSpeed;
            }
        }


        private void Sprint()
        {
            if (_stamina <= 0) return;
            playerSpeed = 9;
            isRunning = true;
        }

        private void RegenerateStamina()
        {
            _stamina = 100f;
        }

        private IEnumerator RegenerationDelay()
        {
            _canRegenerateStamina = false;
            yield return new WaitForSeconds(1.5f);
            _canRegenerateStamina = true;
        }

        private void GainStamina()
        {
            if (energeticVampireEnabled)
                _stamina += 5;
        }

        private void EnableEnergeticVampire()
        {
            energeticVampireEnabled = true;
        }

        private void Dash()
        {
            if (_stamina >= 20) ;
            _stamina -= 20;
            StartCoroutine(RegenerationDelay());
        }

        private void BlockMovement()
        {
            _canMove = false;
        }


        private void OnEnable()
        {
            PlayerDash.PlayerDashed += Dash;
            Portal.NewLevel += RegenerateStamina;
            Enemy.OnEnemyDeath += _handler;
            EnergeticVampireSO.EnableEnergeticVampire += EnableEnergeticVampire;
            PlayerHealth.PlayerDied += BlockMovement;
        }

        private void OnDisable()
        {
            PlayerDash.PlayerDashed -= Dash;
            Portal.NewLevel -= RegenerateStamina;
            Enemy.OnEnemyDeath -= _handler;
            EnergeticVampireSO.EnableEnergeticVampire -= EnableEnergeticVampire;
            PlayerHealth.PlayerDied -= BlockMovement;
        }
    }
}