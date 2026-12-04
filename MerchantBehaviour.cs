using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class MerchantBehaviour : MonoBehaviour
    {
        public Animator animator;
        public RoomBehaviour room;
        public Rigidbody rb;
        public List<Gun> guns = new();
        public Transform[] gunPosition;
        public Transform[] pickUpPosition;
        public WeaponData weaponData;
        public Gun equippedGun;


        [Header("PickUps")] public List<PickUp> pickUps = new();

        public HealPickUp healthPickUp;
        public ManaPickUp manaPickUp;


        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            room = FindFirstObjectByType<RoomBehaviour>();
        }

        void Start()
        {
            SetGunPosition();
            SetPickUpPosition();
        }

        void SetGunPosition()
        {
            var count = 0;
            for (int i = 0; i < guns.Count; i++)
            {
                if (count == 2) break;
                var randomIndex = Random.Range(0, guns.Count);
                if (guns[randomIndex].isEquipped) continue;
                Instantiate(guns[randomIndex], gunPosition[i].position, gunPosition[i].rotation,
                    gunPosition[i]);
                guns[randomIndex].enabled = true;
                guns[randomIndex].GetComponent<SwayAndBob>().enabled = false;
                guns[randomIndex].GetComponent<BoxCollider>().enabled = true;
                guns[randomIndex].GunInformation.gameObject.SetActive(true);
                guns.RemoveAt(randomIndex);
                count++;
            }
        }

        void SetPickUpPosition()
        {
            var count = 0;
            var randomIndex1 = Random.Range(1, 3);
            var randomIndex2 = Random.Range(1, 3);

            for (int i = 0; i < randomIndex1; i++)
            {
                pickUps.Add(healthPickUp);
            }

            for (int i = 0; i < randomIndex2; i++)
            {
                pickUps.Add(manaPickUp);
            }


            for (int i = 0; i < pickUps.Count; i++)
            {
                if (count == 2) break;
                Instantiate(pickUps[i], pickUpPosition[i].position, Quaternion.identity, pickUpPosition[i]);
                count++;
            }
        }

        public void Update()
        {
            var player = FindFirstObjectByType<PlayerMovement>();
            var direction = player.transform.position - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude < 0.001f) return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            Quaternion newRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, 360f * Time.deltaTime);

            rb.MoveRotation(newRotation);
        }

        void SwitchItemStatus(Gun gun)
        {
            foreach (var g in guns)
            {
                if (g.weapon != gun.weapon) g.isEquipped = false;
            }
        }

        void DeletePickUpFromCycle(PickUp pickUp)
        {
            pickUps.Remove(pickUp);
        }

        void OnEnable()
        {
            CheckItem.ItemPickedUp += DeletePickUpFromCycle;
            WeaponSwitching.WeaponSwitched += SwitchItemStatus;
        }

        void OnDisable()
        {
            CheckItem.ItemPickedUp -= DeletePickUpFromCycle;
            WeaponSwitching.WeaponSwitched -= SwitchItemStatus;
        }
    }
}