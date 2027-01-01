using UnityEngine;

namespace ARCombat.Combat
{
    /// <summary>Spawns lightweight humanoid combatants directly in the live AR world.</summary>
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
        private Material armorMaterial;
        private Material accentMaterial;
        private Material skinMaterial;

        private void Awake()
        {
            armorMaterial = CreateMaterial(new Color(0.16f, 0.19f, 0.22f));
            accentMaterial = CreateMaterial(new Color(0.72f, 0.08f, 0.07f));
            skinMaterial = CreateMaterial(new Color(0.48f, 0.34f, 0.27f));
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            return new Material(shader) { color = color };
        }

        private void OnDestroy()
        {
            if (armorMaterial != null) Destroy(armorMaterial);
            if (accentMaterial != null) Destroy(accentMaterial);
            if (skinMaterial != null) Destroy(skinMaterial);
        }

        private void Start()
        {
            if (playerCamera == null) playerCamera = Camera.main;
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
            if (waitingForWave && Time.time >= nextWaveTime) StartWave();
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
                CreateHumanoid("Enemy W" + Wave + " #" + (i + 1), center, i * 0.7f,
                    targetHealth + (Wave - 1) * 15f);
            }
            StateChanged?.Invoke();
        }

        private void CreateHumanoid(string enemyName, Vector3 center, float phase, float health)
        {
            var root = new GameObject(enemyName);
            root.transform.position = center;
            Vector3 facing = Vector3.ProjectOnPlane(playerCamera.transform.position - center, Vector3.up);
            if (facing.sqrMagnitude > 0.001f)
                root.transform.rotation = Quaternion.LookRotation(facing.normalized, Vector3.up);
            root.transform.localScale = Vector3.one * targetScale;

            CreateBodyPart(root.transform, "Torso", PrimitiveType.Capsule,
                new Vector3(0f, 0.02f, 0f), new Vector3(0.48f, 0.66f, 0.28f), armorMaterial);
            CreateBodyPart(root.transform, "Head", PrimitiveType.Sphere,
                new Vector3(0f, 0.53f, 0f), new Vector3(0.29f, 0.29f, 0.29f), skinMaterial);
            CreateBodyPart(root.transform, "Left Shoulder", PrimitiveType.Sphere,
                new Vector3(-0.29f, 0.24f, 0f), new Vector3(0.19f, 0.2f, 0.2f), accentMaterial);
            CreateBodyPart(root.transform, "Right Shoulder", PrimitiveType.Sphere,
                new Vector3(0.29f, 0.24f, 0f), new Vector3(0.19f, 0.2f, 0.2f), accentMaterial);
            CreateBodyPart(root.transform, "Left Arm", PrimitiveType.Capsule,
                new Vector3(-0.34f, -0.04f, 0f), new Vector3(0.14f, 0.42f, 0.14f), armorMaterial,
                Quaternion.Euler(0f, 0f, -9f));
            CreateBodyPart(root.transform, "Right Arm", PrimitiveType.Capsule,
                new Vector3(0.34f, -0.04f, 0f), new Vector3(0.14f, 0.42f, 0.14f), armorMaterial,
                Quaternion.Euler(0f, 0f, 9f));
            CreateBodyPart(root.transform, "Left Leg", PrimitiveType.Capsule,
                new Vector3(-0.13f, -0.53f, 0f), new Vector3(0.18f, 0.5f, 0.2f), armorMaterial);
            CreateBodyPart(root.transform, "Right Leg", PrimitiveType.Capsule,
                new Vector3(0.13f, -0.53f, 0f), new Vector3(0.18f, 0.5f, 0.2f), armorMaterial);

            DamageableTarget damageable = root.AddComponent<DamageableTarget>();
            damageable.SetMaxHealth(health);
            damageable.Eliminated += OnTargetEliminated;
            root.AddComponent<CombatTargetMotion>().Initialize(center, playerCamera.transform.right, phase);
        }

        private static void CreateBodyPart(Transform parent, string partName, PrimitiveType type,
            Vector3 position, Vector3 scale, Material material, Quaternion? rotation = null)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            if (rotation.HasValue) part.transform.localRotation = rotation.Value;
            part.GetComponent<Renderer>().sharedMaterial = material;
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