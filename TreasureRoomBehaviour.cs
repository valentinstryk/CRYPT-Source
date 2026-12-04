using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DungeonMaster.Scripts
{
    public class TreasureRoomBehaviour : RoomBehaviour
    {
        public GameObject[] merchants;
        public List<GameObject> activeMerchants = new List<GameObject>();
        public bool playerEnteredTreasureRoom = false;
        public static event Action<bool> PlayerVisited;

        void Awake()
        {
            isTreasureRoom = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponentInParent<PlayerController>()) return;
            visitedByPlayer = true;
            playerEnteredTreasureRoom = true;
            PlayerVisited?.Invoke(playerEnteredTreasureRoom);
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.GetComponentInParent<PlayerController>()) return;
            visitedByPlayer = false;
            playerEnteredTreasureRoom = false;
            PlayerVisited?.Invoke(playerEnteredTreasureRoom);
        }

        public override void UpdateRoom(bool[] openedEntrances)
        {
            for (int i = 0; i < openedEntrances.Length; i++)
            {
                doors[i].SetActive(openedEntrances[i]);
                walls[i].SetActive(!openedEntrances[i]);
                merchants[i].SetActive(!openedEntrances[i]);
                if (merchants[i].activeSelf) activeMerchants.Add(merchants[i]);
            }


            foreach (var m in activeMerchants)
            {
                m.SetActive(false);
            }

            int randomRange = Random.Range(0, activeMerchants.Count);
            activeMerchants[randomRange].SetActive(true);
        }
    }
}