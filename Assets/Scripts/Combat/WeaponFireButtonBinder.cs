using UnityEngine;
using UnityEngine.UI;

namespace ARCombat.Combat
{
    /// <summary>Connects a runtime UI Button to the local weapon controller.</summary>
    [DisallowMultipleComponent]
    public sealed class WeaponFireButtonBinder : MonoBehaviour
    {
        [SerializeField] private Button fireButton;
        [SerializeField] private WeaponFireController weapon;

        private void Awake()
        {
            if (fireButton == null || weapon == null)
            {
                Debug.LogError("WeaponFireButtonBinder requires both Button and WeaponFireController references.", this);
                enabled = false;
                return;
            }

            fireButton.onClick.AddListener(weapon.Fire);
        }

        private void OnDestroy()
        {
            if (fireButton != null && weapon != null)
                fireButton.onClick.RemoveListener(weapon.Fire);
        }
    }
}