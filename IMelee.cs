namespace DungeonMaster.Scripts
{
    public interface IMelee
    {
        public abstract void MeleeAttack();
        public float dashDistanceJourney { get; set; }
    }
}