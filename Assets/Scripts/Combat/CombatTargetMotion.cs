using UnityEngine;

namespace ARCombat.Combat
{
    /// <summary>Moves a virtual opponent laterally in front of the AR camera.</summary>
    [DisallowMultipleComponent]
    public sealed class CombatTargetMotion : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float amplitude = 0.65f;
        [SerializeField, Min(0f)] private float cyclesPerSecond = 0.22f;
        private Vector3 center;
        private Vector3 axis;
        private float phase;

        public void Initialize(Vector3 worldCenter, Vector3 worldAxis, float phaseOffset)
        {
            center = worldCenter;
            axis = worldAxis.sqrMagnitude > 0.001f ? worldAxis.normalized : Vector3.right;
            phase = phaseOffset;
            transform.position = center;
        }

        private void Update()
        {
            transform.position = center + axis * (Mathf.Sin((Time.time + phase) * cyclesPerSecond * Mathf.PI * 2f) * amplitude);
        }
    }
}