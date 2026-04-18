using UnityEngine;
using Define.Player;

namespace Define.Mining
{
    /// <summary>
    /// Aletlerin base class'i. Pickaxe, Shovel, Brush bundan turer.
    /// </summary>
    public abstract class DigTool
    {
        public abstract string DisplayName { get; }
        public abstract string Icon { get; }               // Metin emoji / kisa etiket
        public virtual int Damage => 1;
        public virtual float Cooldown => 0.4f;
        public virtual float EnergyCost => 2f;
        public virtual float Range => 3f;

        /// <summary>Bu alet bu blogu kirabilir mi?</summary>
        public virtual bool CanAffect(VoxelBlock block)
        {
            return block != null;
        }

        /// <summary>Hit logic. True doner = blok vuruldu/etkilendi.</summary>
        public virtual bool TryHit(VoxelBlock target, PlayerStats stats)
        {
            if (target == null) return false;
            if (!CanAffect(target)) return false;

            if (stats != null)
            {
                if (stats.Energy < EnergyCost) return false;
                stats.DrainEnergy(EnergyCost);
            }

            target.TakeDamage(Damage);
            return true;
        }
    }
}
