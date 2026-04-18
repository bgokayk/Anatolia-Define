using UnityEngine;
using Define.Player;

namespace Define.Mining
{
    /// <summary>
    /// Firca: hasar vermez, yerdeki esyalari 'temizleyerek' degerini 1.5x artirir.
    /// Voxel bloklarini etkilemez.
    /// </summary>
    public class Brush : DigTool
    {
        public override string DisplayName => "Firca";
        public override string Icon => "[B]";
        public override int Damage => 0;
        public override float Cooldown => 0.5f;
        public override float EnergyCost => 0.5f;

        public override bool CanAffect(VoxelBlock block)
        {
            return false; // Firca bloklari etkilemez
        }

        /// <summary>Firca icin ozel: target loot pickup. Voxel block yerine LootPickup'ta calisir.</summary>
        public bool TryCleanLoot(LootPickup pickup, PlayerStats stats)
        {
            if (pickup == null) return false;
            if (stats != null)
            {
                if (stats.Energy < EnergyCost) return false;
                stats.DrainEnergy(EnergyCost);
            }
            pickup.Clean();
            return true;
        }
    }
}
