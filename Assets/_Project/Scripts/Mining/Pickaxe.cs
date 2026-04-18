namespace Define.Mining
{
    /// <summary>
    /// Kazma: tum bloklari kirabilir, orta hizda, standart enerji tuketimi.
    /// </summary>
    public class Pickaxe : DigTool
    {
        public override string DisplayName => "Kazma";
        public override string Icon => "[P]";
        public override int Damage => 1;
        public override float Cooldown => 0.4f;
        public override float EnergyCost => 2f;
    }
}
