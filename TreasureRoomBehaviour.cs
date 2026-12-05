using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DungeonMaster.Scripts
{
    public class TreasureRoomBehaviour : RoomBehaviour
    {
        [SerializeField] private GameObject[] merchants;
        private readonly List<GameObject> _activeMerchants = new();
        private bool _playerEnteredTreasureRoom = false;
        public static event Action<bool> PlayerVisited;

        private void Awake()
        {
            isTreasureRoom = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponentInParent<PlayerController>()) return;
            visitedByPlayer = true;
            _playerEnteredTreasureRoom = true;
            PlayerVisited?.Invoke(_playerEnteredTreasureRoom);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.GetComponentInParent<PlayerController>()) return;
            visitedByPlayer = false;
            _playerEnteredTreasureRoom = false;
            PlayerVisited?.Invoke(_playerEnteredTreasureRoom);
        }

        public override void UpdateRoom(bool[] openedEntrances)
        {
            for (int i = 0; i < openedEntrances.Length; i++)
            {
                doors[i].SetActive(openedEntrances[i]);
                walls[i].SetActive(!openedEntrances[i]);
                merchants[i].SetActive(!openedEntrances[i]);
                if (merchants[i].activeSelf) _activeMerchants.Add(merchants[i]);
            }


            foreach (var m in _activeMerchants)
            {
                m.SetActive(false);
            }

            var randomRange = Random.Range(0, _activeMerchants.Count);
            _activeMerchants[randomRange].SetActive(true);
        }
    }
}