using System;
using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class WeaponSwitching : MonoBehaviour
    {
        #region Fields

        [SerializeField] private WeaponCatalogSO catalog;
        [SerializeField] private Gun selectedGun;
        [SerializeField] private LayerMask targetMask;
        [SerializeField] private Transform weaponHolder;
        private Camera _playerCamera;
        private Gun _selectedGunObj;
        private bool _canCheck = false;

        private PlayerCoins _playerCoins;
        // public Transform gunPos;

        public static event Action<Gun> WeaponSwitched;

        #endregion

        #region UnityFunctions

        void Awake()
        {
            targetMask = LayerMask.GetMask("Weapon");
            _playerCamera = FindFirstObjectByType<Camera>();
            _playerCoins = FindFirstObjectByType<PlayerCoins>();
        }

        void Start()
        {
            SwitchWeapon(selectedGun.weapon);
        }

        void OnEnable() => TreasureRoomBehaviour.PlayerVisited += CanCheck;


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
                    SwitchWeapon(weaponObj.weapon);
                    weaponObj.gameObject.SetActive(false);
                }
            }
        }

        private void SwitchWeapon(WeaponData weapon)
        {
            foreach (var t in catalog.allWeapons)
            {
                if (t == weapon)
                {
                    foreach (Transform w in weaponHolder)
                    {
                        if (w.GetComponentInParent<Gun>()) Destroy(w.gameObject);
                    }

                    selectedGun = Instantiate(t.prefab, weaponHolder);
                    selectedGun.gameObject.SetActive(true);
                    selectedGun.isEquipped = true;
                    selectedGun.GunInformation.gameObject.SetActive(false);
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