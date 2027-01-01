using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARCombat.AR
{
    /// <summary>
    /// Requests environment depth and reports provider support.
    /// Depth availability is device/provider-dependent; never assume it exists.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AROcclusionManager))]
    public sealed class ARDepthCapabilityProbe : MonoBehaviour
    {
        [SerializeField] private AROcclusionManager occlusionManager;
        [SerializeField] private bool requestDepthOnStart = true;

        public bool ProviderSupportsEnvironmentDepth =>
            occlusionManager != null &&
            occlusionManager.descriptor != null &&
            occlusionManager.descriptor.supportsEnvironmentDepthImage;

        public bool IsEnvironmentDepthRunning =>
            occlusionManager != null &&
            occlusionManager.currentEnvironmentDepthMode != EnvironmentDepthMode.Disabled;

        private void Awake()
        {
            if (occlusionManager == null)
                occlusionManager = GetComponent<AROcclusionManager>();
        }

        private void OnEnable()
        {
            if (requestDepthOnStart && occlusionManager != null)
                occlusionManager.requestedEnvironmentDepthMode = EnvironmentDepthMode.Fastest;
        }

        private void Start()
        {
            Debug.Log(
                $"AR depth support: {ProviderSupportsEnvironmentDepth}; " +
                $"requested: {requestDepthOnStart}; active: {IsEnvironmentDepthRunning}",
                this);
        }
    }
}