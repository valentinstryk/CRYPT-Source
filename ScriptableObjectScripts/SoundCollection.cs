using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "NewSoundCollection", menuName = "Dungeon/SoundCollection")]
    public class SoundCollection : ScriptableObject
    {
        [Header("2D")] [SerializeField] private AudioClip[] gunShots;
        [SerializeField] private AudioClip descendSound;
        [SerializeField] private AudioClip coinSound;
        [SerializeField] private AudioClip[] hitSounds;
        [SerializeField] private AudioClip[] footStepSounds;
        [SerializeField] private AudioClip[] runSounds;
        [SerializeField] private AudioClip shoutSound;
        [SerializeField] private AudioClip dashSound;

        [Header("Enemy")] [SerializeField] private AudioClip bossRoar;
        [SerializeField] private AudioClip bossRangeAttack;
        [SerializeField] private AudioClip meleeSwing;
        [SerializeField] private AudioClip meleeAttack;
        [SerializeField] private AudioClip[] rangeAttack;
        [SerializeField] private AudioClip[] enemyWalking;


        public AudioClip[] GunShots => gunShots;
        public AudioClip DescendSound => descendSound;
        public AudioClip CoinSound => coinSound;
        public AudioClip[] HitSounds => hitSounds;

        public AudioClip ShoutSound => shoutSound;

        public AudioClip[] FootStepSounds => footStepSounds;
        public AudioClip[] RunSounds => runSounds;

        public AudioClip DashSound => dashSound;

        public AudioClip[] EnemyWalking => enemyWalking;

        [Header("Music")] [SerializeField] private AudioClip[] music;

        public AudioClip[] Music => music;

        public AudioClip BossRoar => bossRoar;
        public AudioClip MeleeSwing => meleeSwing;

        public AudioClip MeleeAttack => meleeAttack;
        public AudioClip[] RangeAttack => rangeAttack;

        public AudioClip BossRangeAttack => bossRangeAttack;
    }
}