namespace Define.Mining
{
    /// <summary>
    /// Kurek: sadece yumusak bloklarda (HP <= 2) calisir, kazmadan hizli.
    /// </summary>
    public class Shovel : DigTool
    {
        public override string DisplayName => "Kurek";
        public override string Icon => "[S]";
        public override int Damage => 2;
        public override float Cooldown => 0.3f;
        public override float EnergyCost => 1f;

        public override bool CanAffect(VoxelBlock block)
        {
            if (block == null) return false;
            return block.MaxHp <= 2;
        }
    }
}
