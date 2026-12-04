using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class DoorBehaviour : MonoBehaviour
    {
        public RoomBehaviour room;
        private bool _isOpen = false;
        private Animator animator;
        private AudioSource source;
        private bool isPlayer = false;

        void Awake()
        {
            animator = GetComponent<Animator>();
            source = GetComponent<AudioSource>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            isPlayer = true;
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            isPlayer = false;
        }

        void Update()
        {
            if (!isPlayer) return;
            if (Input.GetKeyDown(KeyCode.E) &&
                (room.roomCleared || !room.visitedByPlayer || room.isTreasureRoom))
            {
                if (_isOpen) return;
                Debug.Log("Дверь открыта");
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + 90,
                    transform.eulerAngles.z);
                source.Play();

                _isOpen = true;
            }
        }
    }
}