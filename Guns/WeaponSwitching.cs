using System;
using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class WeaponSwitching : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Gun[] guns;
        [SerializeField] private Gun selectedGun;
        private Camera _playerCamera;
        private Gun _selectedGunObj;
        [SerializeField] private LayerMask targetMask;
        private bool _canCheck = false;

        private PlayerCoins _playerCoins;
        // public Transform gunPos;

        public static event Action<Gun> WeaponSwitched;

        #endregion

        #region UnityFunctions

        void Awake()
        {
            targetMask = LayerMask.GetMask("Weapon");
            selectedGun.isEquipped = true;
            _playerCamera = FindFirstObjectByType<Camera>();
            _playerCoins = FindFirstObjectByType<PlayerCoins>();
        }

        void OnEnable() => TreasureRoomBehaviour.PlayerVisited += CanCheck;

        void Start()
        {
            WeaponSwitched?.Invoke(selectedGun);
        }


        void Update()
        {
            CheckItem();
        }

        void OnDisable() => TreasureRoomBehaviour.PlayerVisited -= CanCheck;

        #endregion

        #region PrivateMethods

        private void CheckItem()
        {
            if (!_canCheck) return;
            Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;


            if (Physics.Raycast(ray, out hit, 10f, targetMask, QueryTriggerInteraction.Ignore))
            {
                var weaponObj = hit.transform.GetComponentInParent<Gun>();
                if (!weaponObj) return;


                if (Input.GetKeyDown(KeyCode.E) &&
                    _playerCoins.PlayerCoinAmount >= weaponObj.weapon.cost)
                {
                    SwitchWeapon(weaponObj);
                    weaponObj.gameObject.SetActive(false);
                }
            }
        }

        private void SwitchWeapon(Gun targetGun)
        {
            foreach (var t in guns)
            {
                if (t.weapon == targetGun.weapon)
                {
                    foreach (var g in guns)
                    {
                        g.gameObject.SetActive(false);
                        g.isEquipped = false;
                    }

                    selectedGun = t;
                    selectedGun.gameObject.SetActive(true);
                    selectedGun.isEquipped = true;
                    selectedGun.GunInformation.enabled = false;
                    selectedGun.GetComponent<BoxCollider>().enabled = false;
                    selectedGun.GetComponent<SwayAndBob>().enabled = true;

                    WeaponSwitched?.Invoke(selectedGun);
                    break;
                }
            }
        }

        private void CanCheck(bool flag)
        {
            _canCheck = flag;
        }

        #endregion
    }
}