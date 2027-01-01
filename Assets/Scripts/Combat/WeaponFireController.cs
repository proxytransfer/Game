using System;
using UnityEngine;
using ARCombat.AR;

namespace ARCombat.Combat
{
    /// <summary>
    /// Local hitscan weapon controller. Bind Fire() to a UI button.
    /// The ray starts at the reticle center; a real AR depth test is a separate
    /// step and must be integrated before claiming that physical furniture blocks shots.
    /// </summary>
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
        [SerializeField, Min(0.01f)] private float shotsPerSecond = 4f;
        [SerializeField] private LayerMask hitMask = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0.01f)] private float tracerDuration = 0.06f;

        public event Action<float> Fired;
        public event Action<IDamageable, float> TargetDamaged;

        private float nextShotTime;
        private float tracerHideTime;
        private bool tracerVisible;

        private void Awake()
        {
            if (aimCamera == null)
                aimCamera = Camera.main;

            SetTracerVisible(false);
        }

        private void Update()
        {
            if (tracerVisible && Time.time >= tracerHideTime)
                SetTracerVisible(false);
        }

        /// <summary>Call from the mobile fire button's OnClick event.</summary>
        public void Fire()
        {
            if (Time.time < nextShotTime)
                return;

            if (aimCamera == null)
            {
                Debug.LogWarning("WeaponFireController: aim camera is not assigned.", this);
                return;
            }

            nextShotTime = Time.time + (1f / shotsPerSecond);

            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 endPoint = ray.origin + ray.direction * rangeMeters;

            bool hitVirtual = Physics.Raycast(ray, out RaycastHit hit, rangeMeters, hitMask, QueryTriggerInteraction.Ignore);
            float testedDistance = hitVirtual ? hit.distance : rangeMeters;
            float realDepth = 0f;
            bool blockedByRealSurface = depthShotValidator != null &&
                depthShotValidator.IsRealSurfaceBlocking(testedDistance, out realDepth);

            if (blockedByRealSurface)
            {
                // At the center reticle, depth is camera-forward Z. The center ray
                // is aligned with camera forward, so this is a usable first-order endpoint.
                endPoint = ray.origin + ray.direction * realDepth;
            }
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

        private void ShowTracer(Vector3 start, Vector3 end)
        {
            if (tracer == null)
                return;

            tracer.positionCount = 2;
            tracer.SetPosition(0, start);
            tracer.SetPosition(1, end);
            SetTracerVisible(true);
            tracerHideTime = Time.time + tracerDuration;
        }

        private void SetTracerVisible(bool visible)
        {
            tracerVisible = visible;
            if (tracer != null)
                tracer.enabled = visible;
        }
    }
}