using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARCombat.AR
{
    /// <summary>
    /// Samples the center pixel of ARCore's environment depth image at shot time.
    /// This is a conservative center-reticle occlusion test, not a full scene mesh.
    /// Depth values are camera-forward Z in meters, not Euclidean ray length.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ARDepthShotValidator : MonoBehaviour
    {
        [SerializeField] private AROcclusionManager occlusionManager;
        [SerializeField, Min(0f)] private float occlusionMarginMeters = 0.12f;
        [SerializeField, Min(0f)] private float minimumValidDepthMeters = 0.15f;
        [SerializeField, Min(0f)] private float maximumValidDepthMeters = 20f;

        public bool IsAvailable =>
            occlusionManager != null &&
            occlusionManager.descriptor != null &&
            occlusionManager.descriptor.supportsEnvironmentDepthImage;

        private void Awake()
        {
            if (occlusionManager == null)
                occlusionManager = GetComponent<AROcclusionManager>();
        }

        /// <summary>
        /// Returns true when a real surface is confidently closer than the virtual hit.
        /// If depth is unavailable or invalid, returns false and leaves virtual gameplay usable.
        /// </summary>
        public bool IsRealSurfaceBlocking(float virtualHitDistanceMeters, out float realDepthMeters)
        {
            realDepthMeters = 0f;

            if (occlusionManager == null ||
                !occlusionManager.TryAcquireEnvironmentDepthCpuImage(out XRCpuImage image))
                return false;

            using (image)
            {
                if (image.width <= 0 || image.height <= 0 || image.planeCount == 0)
                    return false;

                XRCpuImage.Plane plane = image.GetPlane(0);
                int x = image.width / 2;
                int y = image.height / 2;
                int offset = y * plane.rowStride + x * plane.pixelStride;

                if (offset < 0 || offset >= plane.data.Length)
                    return false;

                float depth;
                if (image.format == XRCpuImage.Format.DepthFloat32)
                {
                    if (offset + sizeof(float) > plane.data.Length)
                        return false;

                    byte[] bytes = new byte[sizeof(float)];
                    for (int i = 0; i < bytes.Length; i++)
                        bytes[i] = plane.data[offset + i];
                    depth = BitConverter.ToSingle(bytes, 0);
                }
                else if (image.format == XRCpuImage.Format.DepthUint16)
                {
                    if (offset + sizeof(ushort) > plane.data.Length)
                        return false;

                    ushort millimeters = (ushort)(plane.data[offset] | (plane.data[offset + 1] << 8));
                    depth = millimeters * 0.001f;
                }
                else
                {
                    return false;
                }

                if (float.IsNaN(depth) || float.IsInfinity(depth) ||
                    depth < minimumValidDepthMeters || depth > maximumValidDepthMeters)
                    return false;

                realDepthMeters = depth;
                return depth + occlusionMarginMeters < virtualHitDistanceMeters;
            }
        }

        private void OnValidate()
        {
            maximumValidDepthMeters = Mathf.Max(minimumValidDepthMeters, maximumValidDepthMeters);
        }
    }
}