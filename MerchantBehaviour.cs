using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class MerchantBehaviour : MonoBehaviour
    {
        public Animator animator;
        public RoomBehaviour room;
        public Rigidbody rb;
        public Gun[] guns;
        public Transform[] itemPosition;
        public WeaponData weaponData;


        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            room = FindFirstObjectByType<RoomBehaviour>();
            SetItemPosition();
        }

        void SetItemPosition()
        {
            for (int i = 0; i < guns.Length; i++)
            {
                Instantiate(guns[i], itemPosition[i].position, itemPosition[i].rotation, itemPosition[i]);
            }
        }

        public void Update()
        {
            var player = FindFirstObjectByType<PlayerMovement>();
//            if (room.visitedByPlayer) animator.SetTrigger("Welcome");
            var lookingDirection = transform.forward;
            var enemyRot = Vector3.Cross(lookingDirection, player.transform.position).normalized;
            var rotZ = enemyRot.y;
            if (rotZ > 0.0f || rotZ < 0.0f)
            {
                transform.Rotate(0, rotZ * 350 * Time.deltaTime, 0);
            }
        }
    }
}