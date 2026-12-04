using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class CheckItem : MonoBehaviour
    {
        private Camera playerCamera;
        [SerializeField] private PlayerCoins playerCoins;
        [SerializeField] private LayerMask layerMask;
        [SerializeField] private bool canCheck = false;

        public static event Action<PickUp> ItemPickedUp;

        void Awake()
        {
            playerCamera = Camera.main;
        }

        void CheckPickUp()
        {
            if (!canCheck) return;
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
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

        void Update()
        {
            CheckPickUp();
        }

        void CanCheck(bool flag)
        {
            canCheck = flag;
        }

        void OnEnable()
        {
            TreasureRoomBehaviour.PlayerVisited += CanCheck;
        }

        void OnDisable()
        {
            TreasureRoomBehaviour.PlayerVisited -= CanCheck;
        }
    }
}