using UnityEngine;

namespace ARCombat.Combat
{
    /// <summary>First-person weapon presentation: shot recoil and return-to-rest animation.</summary>
    [DisallowMultipleComponent]
    public sealed class WeaponPresentationController : MonoBehaviour
    {
        [SerializeField] private WeaponFireController weapon;
        [SerializeField, Min(0f)] private float recoilDistance = 0.055f;
        [SerializeField, Min(0f)] private float recoilAngle = 5.5f;
        [SerializeField, Min(1f)] private float returnSpeed = 18f;

        private Vector3 restPosition;
        private Quaternion restRotation;
        private float recoil;
        private bool initialized;

        public void Bind(WeaponFireController controller)
        {
            if (weapon != null) weapon.Fired -= OnFired;
            weapon = controller;
            if (weapon != null) weapon.Fired += OnFired;
        }

        private void Awake()
        {
            restPosition = transform.localPosition;
            restRotation = transform.localRotation;
            initialized = true;
            if (weapon != null) weapon.Fired += OnFired;
        }

        private void OnEnable()
        {
            if (initialized && weapon != null) weapon.Fired += OnFired;
        }

        private void OnDisable()
        {
            if (weapon != null) weapon.Fired -= OnFired;
        }

        private void OnDestroy()
        {
            if (weapon != null) weapon.Fired -= OnFired;
        }

        private void OnFired(float ignored)
        {
            recoil = 1f;
        }

        private void LateUpdate()
        {
            recoil = Mathf.MoveTowards(recoil, 0f, Time.deltaTime * returnSpeed);
            float eased = recoil * recoil;
            transform.localPosition = restPosition + Vector3.back * (recoilDistance * eased);
            transform.localRotation = restRotation * Quaternion.Euler(-recoilAngle * eased, 0f, 0f);
        }
    }
}