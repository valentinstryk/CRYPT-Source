using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class BossFactory : EnemyFactory
    {
        [SerializeField]private Boss boss;

        public override Enemy SpawnEnemy(Vector3 position)
        {
            var enemy = Instantiate(boss, position, Quaternion.identity, transform);
            enemy.Init(null, position, MyMultiplier);
            return enemy;
        }

        public override void DestroyMobs()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }
    }
}