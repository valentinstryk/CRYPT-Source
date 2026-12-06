using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class MerchantBehaviour : MonoBehaviour
    {
        [Header("Guns")]
        private readonly HashSet<WeaponData> _activeGuns = new();
        private readonly HashSet<WeaponData> _inActiveGuns = new();
        private Rigidbody _rb;
        [SerializeField] private WeaponCatalogSO catalog;
        [SerializeField] private Transform[] gunPosition;


        [Header("PickUps")]
        [SerializeField] private HealPickUp healthPickUp;
        [SerializeField] private ManaPickUp manaPickUp;
        [SerializeField] private Transform[] pickUpPosition;
        private readonly List<PickUp> _pickUps = new();


        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            SetGunPosition();
            SetPickUpPosition();
        }

        private void SetGunPosition()
        {
            var count = 0;
            for (int i = 0; i < catalog.allWeapons.Length; i++)
            {
                if (count == 2) break;
                var randomIndex = Random.Range(0, catalog.allWeapons.Length);
                if (catalog.allWeapons[randomIndex].prefab.isEquipped) continue;
                if (!_activeGuns.Add(catalog.allWeapons[randomIndex]) ||
                    _inActiveGuns.Contains(catalog.allWeapons[randomIndex])) continue;
                var gun = Instantiate(catalog.allWeapons[randomIndex].prefab, gunPosition[i].position,
                    gunPosition[i].rotation,
                    gunPosition[i]);
                gun.GetComponent<SwayAndBob>().enabled = false;
                gun.GetComponent<BoxCollider>().enabled = true;
                gun.gameObject.SetActive(true);
                _activeGuns.Add(gun.weapon);
                count++;
            }
        }

        private void SetPickUpPosition()
        {
            var count = 0;
            var randomIndex1 = Random.Range(1, 3);
            var randomIndex2 = Random.Range(1, 3);

            for (int i = 0; i < randomIndex1; i++)
            {
                _pickUps.Add(healthPickUp);
            }

            for (int i = 0; i < randomIndex2; i++)
            {
                _pickUps.Add(manaPickUp);
            }


            for (int i = 0; i < _pickUps.Count; i++)
            {
                if (count == 2) break;
                Instantiate(_pickUps[i], pickUpPosition[i].position, _pickUps[i].transform.rotation, pickUpPosition[i]);
                count++;
            }
        }

        private void Update()
        {
            var player = FindFirstObjectByType<PlayerMovement>();
            var direction = player.transform.position - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude < 0.001f) return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            Quaternion newRotation = Quaternion.RotateTowards(_rb.rotation, targetRotation, 360f * Time.deltaTime);
            

            _rb.MoveRotation(newRotation);
        }

        private void SwitchItemStatus(Gun gun)
        {
            foreach (var g in catalog.allWeapons)
            {
                if (g != gun.weapon) g.prefab.isEquipped = false;
            }
        }

        private void DeletePickUpFromCycle(PickUp pickUp)
        {
            _pickUps.Remove(pickUp);
        }

        private void DeleteGunFromList(Gun gun)
        {
            _activeGuns.Remove(gun.weapon);
            _inActiveGuns.Add(gun.weapon);
        }

        private void OnEnable()
        {
            CheckItem.ItemPickedUp += DeletePickUpFromCycle;
            WeaponSwitching.WeaponSwitched += SwitchItemStatus;
            WeaponSwitching.WeaponSwitched += DeleteGunFromList;
        }

        private void OnDisable()
        {
            CheckItem.ItemPickedUp -= DeletePickUpFromCycle;
            WeaponSwitching.WeaponSwitched -= SwitchItemStatus;
            WeaponSwitching.WeaponSwitched -= DeleteGunFromList;
        }
    }
}