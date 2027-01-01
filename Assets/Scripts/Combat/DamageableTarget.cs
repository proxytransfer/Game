using UnityEngine;

namespace ARCombat.Combat
{
    /// <summary>
    /// Simple local target used to validate hit registration before multiplayer.
    /// Attach to a collider-backed target object in the Unity test scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DamageableTarget : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnElimination;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsEliminated => CurrentHealth <= 0f;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void ApplyDamage(float amount)
        {
            if (IsEliminated || amount <= 0f)
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

            if (IsEliminated && destroyOnElimination)
                Destroy(gameObject);
        }

        private void OnValidate()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
        }
    }
}