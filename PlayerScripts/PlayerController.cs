using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerMagic playerMagic;
        [SerializeField] private PlayerDash playerDash;
        
        public PlayerMovement Movement => playerMovement;
        public PlayerHealth Health => playerHealth;
        public PlayerMagic Magic => playerMagic;
        
        public PlayerDash Dash => playerDash;
    }
}