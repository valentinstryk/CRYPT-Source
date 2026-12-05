using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class DoorBehaviour : MonoBehaviour
    {
        [SerializeField] private RoomBehaviour room;
        private bool _isOpen = false;
        private AudioSource _source;
        private bool _isPlayer = false;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _isPlayer = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _isPlayer = false;
        }

        private void Update()
        {
            if (!_isPlayer) return;
            if (Input.GetKeyDown(KeyCode.E) &&
                (room.roomCleared || !room.visitedByPlayer || room.isTreasureRoom))
            {
                if (_isOpen) return;
                Debug.Log("Дверь открыта");
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + 90,
                    transform.eulerAngles.z);
                _source.Play();

                _isOpen = true;
            }
        }
    }
}