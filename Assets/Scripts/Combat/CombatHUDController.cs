using UnityEngine;
using UnityEngine.UI;

namespace ARCombat.Combat
{
    /// <summary>Refreshes combat HUD labels from the live weapon and wave systems.</summary>
    [DisallowMultipleComponent]
    public sealed class CombatHUDController : MonoBehaviour
    {
        [SerializeField] private WeaponFireController weapon;
        [SerializeField] private CombatWaveSpawner waves;
        [SerializeField] private Text ammoText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text waveText;
        [SerializeField] private Text statusText;

        private void Start()
        {
            if (weapon != null)
                weapon.AmmoChanged += Refresh;
            if (waves != null)
                waves.StateChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (weapon != null)
                weapon.AmmoChanged -= Refresh;
            if (waves != null)
                waves.StateChanged -= Refresh;
        }

        public void Refresh()
        {
            if (weapon != null && ammoText != null)
                ammoText.text = "MUNIÇÃO  " + weapon.CurrentMagazine + " / " + weapon.ReserveAmmo;
            if (waves != null)
            {
                if (scoreText != null) scoreText.text = "PONTOS  " + waves.Score;
                if (waveText != null) waveText.text = "ONDA  " + waves.Wave + "   INIMIGOS  " + waves.RemainingTargets;
            }
            if (statusText != null)
                statusText.text = weapon != null && weapon.IsReloading ? "RECARREGANDO..." : "COMBATE";
        }
    }
}