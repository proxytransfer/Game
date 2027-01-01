using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARCombat.AR
{
    /// <summary>
    /// Reports AR session state for on-device diagnostics.
    /// Attach to a scene object alongside an ARSession.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ARSessionDiagnostics : MonoBehaviour
    {
        [SerializeField] private ARSession session;

        public ARSessionState CurrentState => ARSession.state;
        public string CurrentStateReason => ARSession.notTrackingReason.ToString();

        private void Awake()
        {
            if (session == null)
                session = FindFirstObjectByType<ARSession>();
        }

        private void OnEnable()
        {
            ARSession.stateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            ARSession.stateChanged -= OnStateChanged;
        }

        private void OnStateChanged(ARSessionStateChangedEventArgs args)
        {
            Debug.Log($"AR session state: {args.state}; tracking reason: {ARSession.notTrackingReason}", this);
        }
    }
}