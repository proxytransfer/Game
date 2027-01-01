using UnityEngine;
using UnityEngine.UI;

namespace ARCombat.Combat
{
    [DisallowMultipleComponent]
    public sealed class WeaponReloadButtonBinder : MonoBehaviour
    {
        [SerializeField] private Button reloadButton;
        [SerializeField] private WeaponFireController weapon;

        private void Awake()
        {
            if (reloadButton == null || weapon == null)
            {
                Debug.LogError("WeaponReloadButtonBinder requires button and weapon references.", this);
                enabled = false;
                return;
            }
            reloadButton.onClick.AddListener(weapon.Reload);
        }

        private void OnDestroy()
        {
            if (reloadButton != null && weapon != null)
                reloadButton.onClick.RemoveListener(weapon.Reload);
        }
    }
}