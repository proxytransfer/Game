using UnityEngine;

namespace ARCombat.Combat
{
    /// <summary>Creates successive local enemy waves in the player's AR view.</summary>
    [DisallowMultipleComponent]
    public sealed class CombatWaveSpawner : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField, Min(1f)] private float spawnDistance = 4f;
        [SerializeField, Min(1)] private int targetsPerWave = 3;
        [SerializeField, Min(1f)] private float targetHealth = 100f;
        [SerializeField, Min(0f)] private float respawnDelay = 1.25f;
        [SerializeField, Min(0.1f)] private float targetScale = 0.8f;

        public int Score { get; private set; }
        public int Wave { get; private set; }
        public int Eliminations { get; private set; }
        public int RemainingTargets { get; private set; }
        public System.Action StateChanged;

        private float nextWaveTime;
        private bool waitingForWave;

        private void Start()
        {
            if (playerCamera == null)
                playerCamera = Camera.main;
            if (playerCamera == null)
            {
                Debug.LogError("CombatWaveSpawner: player camera is missing.", this);
                enabled = false;
                return;
            }
            StartWave();
        }

        private void Update()
        {
            if (waitingForWave && Time.time >= nextWaveTime)
                StartWave();
        }

        private void StartWave()
        {
            waitingForWave = false;
            Wave++;
            RemainingTargets = targetsPerWave + (Wave - 1);
            for (int i = 0; i < RemainingTargets; i++)
            {
                float lane = (i - (RemainingTargets - 1) * 0.5f) * 1.15f;
                Vector3 center = playerCamera.transform.position +
                    playerCamera.transform.forward * spawnDistance +
                    playerCamera.transform.right * lane;
                GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                enemy.name = "Enemy W" + Wave + " #" + (i + 1);
                enemy.transform.position = center;
                enemy.transform.localScale = new Vector3(targetScale * 0.65f, targetScale, targetScale * 0.65f);
                Renderer renderer = enemy.GetComponent<Renderer>();
                renderer.material = new Material(Shader.Find("Standard")) { color = new Color(0.78f, 0.08f, 0.07f) };
                DamageableTarget damageable = enemy.AddComponent<DamageableTarget>();
                damageable.SetMaxHealth(targetHealth + (Wave - 1) * 15f);
                damageable.Eliminated += OnTargetEliminated;
                CombatTargetMotion motion = enemy.AddComponent<CombatTargetMotion>();
                motion.Initialize(center, playerCamera.transform.right, i * 0.7f);
            }
            StateChanged?.Invoke();
        }

        private void OnTargetEliminated(DamageableTarget target)
        {
            target.Eliminated -= OnTargetEliminated;
            Destroy(target.gameObject);
            Score += 100;
            Eliminations++;
            RemainingTargets = Mathf.Max(0, RemainingTargets - 1);
            StateChanged?.Invoke();
            if (RemainingTargets == 0)
            {
                waitingForWave = true;
                nextWaveTime = Time.time + respawnDelay;
            }
        }
    }
}