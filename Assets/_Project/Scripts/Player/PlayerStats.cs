using System;
using UnityEngine;
using Define.Core;

namespace Define.Player
{
    /// <summary>
    /// Oyuncunun enerji/aclik/susuzluk durumlari. Time-based decay.
    /// Sifira dustuginde OnStatCritical event yayilir (UI uyarisi, can azalmasi vs.).
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("Stats (0-100)")]
        [SerializeField, Range(0f, 100f)] private float energy = 100f;
        [SerializeField, Range(0f, 100f)] private float hunger = 100f;
        [SerializeField, Range(0f, 100f)] private float thirst = 100f;

        [Header("Decay (override varsayilan)")]
        [SerializeField] private float energyDecayPerSec = GameConstants.ENERGY_DECAY_PER_SEC;
        [SerializeField] private float hungerDecayPerSec = GameConstants.HUNGER_DECAY_PER_SEC;
        [SerializeField] private float thirstDecayPerSec = GameConstants.THIRST_DECAY_PER_SEC;

        public float Energy => energy;
        public float Hunger => hunger;
        public float Thirst => thirst;

        public event Action<float, float, float> OnStatsChanged; // energy, hunger, thirst
        public event Action<string> OnStatCritical; // "energy" | "hunger" | "thirst"

        private bool energyCritical, hungerCritical, thirstCritical;

        void Update()
        {
            float dt = Time.deltaTime;
            energy = Mathf.Max(0f, energy - energyDecayPerSec * dt);
            hunger = Mathf.Max(0f, hunger - hungerDecayPerSec * dt);
            thirst = Mathf.Max(0f, thirst - thirstDecayPerSec * dt);

            CheckCritical();
            OnStatsChanged?.Invoke(energy, hunger, thirst);
        }

        public void DrainEnergy(float amount)
        {
            if (amount <= 0f) return;
            energy = Mathf.Max(0f, energy - amount);
            CheckCritical();
            OnStatsChanged?.Invoke(energy, hunger, thirst);
        }

        public void RestoreEnergy(float amount)
        {
            if (amount <= 0f) return;
            energy = Mathf.Min(100f, energy + amount);
            if (energy > 15f) energyCritical = false;
            OnStatsChanged?.Invoke(energy, hunger, thirst);
        }

        public void Eat(float amount)
        {
            hunger = Mathf.Min(100f, hunger + amount);
            if (hunger > 15f) hungerCritical = false;
            OnStatsChanged?.Invoke(energy, hunger, thirst);
        }

        public void Drink(float amount)
        {
            thirst = Mathf.Min(100f, thirst + amount);
            if (thirst > 15f) thirstCritical = false;
            OnStatsChanged?.Invoke(energy, hunger, thirst);
        }

        public void FullReset()
        {
            energy = hunger = thirst = 100f;
            energyCritical = hungerCritical = thirstCritical = false;
            OnStatsChanged?.Invoke(energy, hunger, thirst);
        }

        private void CheckCritical()
        {
            if (!energyCritical && energy < 15f) { energyCritical = true; OnStatCritical?.Invoke("energy"); }
            if (!hungerCritical && hunger < 15f) { hungerCritical = true; OnStatCritical?.Invoke("hunger"); }
            if (!thirstCritical && thirst < 15f) { thirstCritical = true; OnStatCritical?.Invoke("thirst"); }
        }
    }
}
