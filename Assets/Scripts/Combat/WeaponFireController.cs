using System;
using UnityEngine;
using ARCombat.AR;

namespace ARCombat.Combat
{
    /// <summary>Mobile hitscan weapon with magazine, reload and optional AR depth gating.</summary>
    [DisallowMultipleComponent]
    public sealed class WeaponFireController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform muzzle;
        [SerializeField] private LineRenderer tracer;
        [SerializeField] private ARDepthShotValidator depthShotValidator;

        [Header("Weapon")]
        [SerializeField, Min(0.1f)] private float damage = 25f;
        [SerializeField, Min(1f)] private float rangeMeters = 30f;
        [SerializeField, Min(0.01f)] private float shotsPerSecond = 5f;
        [SerializeField] private LayerMask hitMask = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0.01f)] private float tracerDuration = 0.06f;
        [SerializeField, Min(1)] private int magazineSize = 12;
        [SerializeField, Min(0)] private int reserveAmmo = 72;
        [SerializeField, Min(0.1f)] private float reloadDuration = 1.35f;

        public event Action<float> Fired;
        public event Action<IDamageable, float> TargetDamaged;
        public event Action AmmoChanged;

        public int CurrentMagazine { get; private set; }
        public int ReserveAmmo => reserveAmmo;
        public bool IsReloading { get; private set; }

        private float nextShotTime;
        private float tracerHideTime;
        private float reloadCompleteTime;
        private bool tracerVisible;

        private void Awake()
        {
            if (aimCamera == null) aimCamera = Camera.main;
            CurrentMagazine = magazineSize;
            SetTracerVisible(false);
        }

        private void Update()
        {
            if (tracerVisible && Time.time >= tracerHideTime) SetTracerVisible(false);
            if (IsReloading && Time.time >= reloadCompleteTime)
            {
                int needed = magazineSize - CurrentMagazine;
                int loaded = Mathf.Min(needed, reserveAmmo);
                CurrentMagazine += loaded;
                reserveAmmo -= loaded;
                IsReloading = false;
                AmmoChanged?.Invoke();
            }
        }

        public void Fire()
        {
            if (IsReloading || Time.time < nextShotTime) return;
            if (aimCamera == null)
            {
                Debug.LogWarning("WeaponFireController: aim camera is not assigned.", this);
                return;
            }
            if (CurrentMagazine <= 0)
            {
                if (reserveAmmo > 0) Reload();
                return;
            }

            nextShotTime = Time.time + (1f / shotsPerSecond);
            CurrentMagazine--;
            AmmoChanged?.Invoke();

            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 endPoint = ray.origin + ray.direction * rangeMeters;
            bool hitVirtual = Physics.Raycast(ray, out RaycastHit hit, rangeMeters, hitMask, QueryTriggerInteraction.Ignore);
            float testedDistance = hitVirtual ? hit.distance : rangeMeters;
            float realDepth = 0f;
            bool blockedByRealSurface = depthShotValidator != null &&
                depthShotValidator.IsRealSurfaceBlocking(testedDistance, out realDepth);

            if (blockedByRealSurface)
                endPoint = ray.origin + ray.direction * realDepth;
            else if (hitVirtual)
            {
                endPoint = hit.point;
                IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null)
                {
                    target.ApplyDamage(damage);
                    TargetDamaged?.Invoke(target, damage);
                }
            }

            ShowTracer(muzzle != null ? muzzle.position : ray.origin, endPoint);
            Fired?.Invoke(rangeMeters);
        }

        public void Reload()
        {
            if (IsReloading || CurrentMagazine >= magazineSize || reserveAmmo <= 0) return;
            IsReloading = true;
            reloadCompleteTime = Time.time + reloadDuration;
            AmmoChanged?.Invoke();
        }

        private void ShowTracer(Vector3 start, Vector3 end)
        {
            if (tracer == null) return;
            tracer.positionCount = 2;
            tracer.SetPosition(0, start);
            tracer.SetPosition(1, end);
            SetTracerVisible(true);
            tracerHideTime = Time.time + tracerDuration;
        }

        private void SetTracerVisible(bool visible)
        {
            tracerVisible = visible;
            if (tracer != null) tracer.enabled = visible;
        }

        private void OnValidate()
        {
            magazineSize = Mathf.Max(1, magazineSize);
            shotsPerSecond = Mathf.Max(0.01f, shotsPerSecond);
        }
    }
}