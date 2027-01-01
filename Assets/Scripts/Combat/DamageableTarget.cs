using System;
using UnityEngine;

namespace ARCombat.Combat
{
    /// <summary>Health and elimination contract for a virtual combatant.</summary>
    [DisallowMultipleComponent]
    public sealed class DamageableTarget : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnElimination;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsEliminated => CurrentHealth <= 0f;
        public event Action<DamageableTarget> Eliminated;
        public event Action<float, float> HealthChanged;

        private void Awake() { CurrentHealth = maxHealth; }

        public void SetMaxHealth(float value)
        {
            maxHealth = Mathf.Max(1f, value);
            CurrentHealth = maxHealth;
        }

        public void ApplyDamage(float amount)
        {
            if (IsEliminated || amount <= 0f) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (IsEliminated)
            {
                Eliminated?.Invoke(this);
                if (destroyOnElimination) Destroy(gameObject);
            }
        }

        private void OnValidate() { maxHealth = Mathf.Max(1f, maxHealth); }
    }
}