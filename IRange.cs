namespace DungeonMaster.Scripts
{
    public interface IRange
    {
        public abstract void RangeAttack();
        public float enemyProjectileSpeed { get; set; }
    }
}