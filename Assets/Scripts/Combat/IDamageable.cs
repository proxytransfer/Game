namespace ARCombat.Combat
{
    /// <summary>
    /// Contract for targets that can receive simulated weapon damage.
    /// </summary>
    public interface IDamageable
    {
        void ApplyDamage(float amount);
    }
}