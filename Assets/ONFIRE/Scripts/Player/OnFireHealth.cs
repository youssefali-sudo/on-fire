using System;
using UnityEngine;

namespace OnFire.Player
{
    /// <summary>
    /// Local prototype health state. Network authority will be added with the
    /// multiplayer layer; clients must not authoritatively modify health.
    /// </summary>
    public sealed class OnFireHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 100;

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsEliminated => CurrentHealth <= 0;

        public event Action<int, int> HealthChanged;
        public event Action Eliminated;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void ApplyDamage(int amount)
        {
            if (amount <= 0 || IsEliminated)
                return;

            int previous = CurrentHealth;
            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

            if (CurrentHealth != previous)
                HealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth == 0)
                Eliminated?.Invoke();
        }

        public void RestoreHealth(int amount)
        {
            if (amount <= 0 || IsEliminated)
                return;

            int previous = CurrentHealth;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);

            if (CurrentHealth != previous)
                HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void ResetHealth()
        {
            CurrentHealth = maxHealth;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
    }
}
