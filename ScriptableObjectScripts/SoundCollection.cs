using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "NewSoundCollection", menuName = "Dungeon/SoundCollection")]
    public class SoundCollection : ScriptableObject
    {
        public AudioClip[] sounds;
        
        
    }
}