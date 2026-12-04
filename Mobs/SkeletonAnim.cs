using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SkeletonAnim : MonoBehaviour
    {
        private Skeleton skeleton;

        void Awake() => skeleton = GetComponentInParent<Skeleton>();

        public void PlayEnemyFootStepSound() => skeleton.EnemyFootStepSound();
        public void PlaySwingSound() => skeleton.EnemySwingSound();
    }
}