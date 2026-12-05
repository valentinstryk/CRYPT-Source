using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class CheckItem : MonoBehaviour
    {
        private Camera _playerCamera;
        [SerializeField] private PlayerCoins playerCoins;
        [SerializeField] private LayerMask layerMask;
        [SerializeField] private bool canCheck = false;

        public static event Action<PickUp> ItemPickedUp;

        private void Awake()
        {
            _playerCamera = Camera.main;
        }

        private void CheckPickUp()
        {
            if (!canCheck) return;
            Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 10f, layerMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform.GetComponentInParent<PickUp>() == null) return;
                var pickUp = hit.transform.GetComponentInParent<PickUp>();
                if (Input.GetKeyDown(KeyCode.E) && playerCoins.PlayerCoinAmount >= pickUp.Cost)
                {
                    pickUp.ApplyBonus();
                    ItemPickedUp?.Invoke(pickUp);
                    Destroy(pickUp.gameObject);
                }
            }
        }

        private void Update()
        {
            CheckPickUp();
        }

        private void CanCheck(bool flag)
        {
            canCheck = flag;
        }

       private void OnEnable()
        {
            TreasureRoomBehaviour.PlayerVisited += CanCheck;
        }

        private void OnDisable()
        {
            TreasureRoomBehaviour.PlayerVisited -= CanCheck;
        }
    }
}