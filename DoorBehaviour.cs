using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class DoorBehaviour : MonoBehaviour
    {
        public RoomBehaviour room;
        void OnTriggerStay(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            if (Input.GetKeyDown(KeyCode.E) && (room.roomCleared || !room.visitedByPlayer || room.isTreasureRoom) )
            {
                Debug.Log("Дверь открыта");
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + 90, transform.eulerAngles.z);
            }
            
        }
    }
}