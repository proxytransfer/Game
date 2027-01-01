#if UNITY_EDITOR
using ARCombat.AR;
using ARCombat.Combat;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem.UI;

namespace ARCombat.Editor
{
    public static class ARCombatSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/ARCombat.unity";

        [MenuItem("AR Combat/Build REV 0.4 AR FPS Combat Scene")]
        public static void BuildScene()
        {
            BuildSceneInternal(false);
        }

        /// <summary>Non-interactive scene generation for CI builds.</summary>
        public static void BuildSceneForCI()
        {
            BuildSceneInternal(true);
        }

        private static void BuildSceneInternal(bool batchMode)
        {
            if (!batchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EnsureFolder("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sessionObject = new GameObject("AR Session");
            sessionObject.AddComponent<ARSession>();
            sessionObject.AddComponent<ARInputManager>();

            var originObject = new GameObject("XR Origin");
            var origin = originObject.AddComponent<XROrigin>();

            var offsetObject = new GameObject("Camera Offset");
            offsetObject.transform.SetParent(originObject.transform, false);
            origin.CameraFloorOffsetObject = offsetObject;

            var cameraObject = new GameObject("AR Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(offsetObject.transform, false);

            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 50f;

            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<TrackedPoseDriver>();
            cameraObject.AddComponent<ARCameraManager>();
            cameraObject.AddComponent<ARCameraBackground>();

            var occlusion = cameraObject.AddComponent<AROcclusionManager>();
            occlusion.requestedEnvironmentDepthMode = UnityEngine.XR.ARSubsystems.EnvironmentDepthMode.Fastest;
            occlusion.requestedOcclusionPreferenceMode = UnityEngine.XR.ARSubsystems.OcclusionPreferenceMode.PreferEnvironmentOcclusion;
            cameraObject.AddComponent<ARDepthCapabilityProbe>();
            cameraObject.AddComponent<ARDepthShotValidator>();
            origin.Camera = camera;

            sessionObject.AddComponent<ARSessionDiagnostics>();

            var weaponRoot = new GameObject("Weapon System");
            var weapon = weaponRoot.AddComponent<WeaponFireController>();
            var weaponSerialized = new SerializedObject(weapon);
            weaponSerialized.FindProperty("aimCamera").objectReferenceValue = camera;
            weaponSerialized.FindProperty("depthShotValidator").objectReferenceValue = cameraObject.GetComponent<ARDepthShotValidator>();

            var weaponVisual = BuildWeaponVisual(camera.transform);
            var weaponPresentation = weaponVisual.AddComponent<WeaponPresentationController>();
            weaponPresentation.Bind(weapon);
            weaponSerialized.FindProperty("muzzle").objectReferenceValue = weaponVisual.transform.Find("Muzzle");
            weaponSerialized.ApplyModifiedPropertiesWithoutUndo();

            var tracerObject = new GameObject("Shot Tracer");
            var tracer = tracerObject.AddComponent<LineRenderer>();
            tracer.useWorldSpace = true;
            tracer.positionCount = 2;
            tracer.startWidth = 0.012f;
            tracer.endWidth = 0.004f;
            tracer.material = new Material(Shader.Find("Sprites/Default"));
            tracer.startColor = new Color(1f, 0.82f, 0.25f, 1f);
            tracer.endColor = new Color(1f, 0.25f, 0.08f, 0.1f);
            tracer.enabled = false;
            weaponSerialized = new SerializedObject(weapon);
            weaponSerialized.FindProperty("tracer").objectReferenceValue = tracer;
            weaponSerialized.ApplyModifiedPropertiesWithoutUndo();


            var canvasObject = new GameObject("Combat HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            BuildReticle(canvas.transform);
            var fireButton = BuildFireButton(canvas.transform);
            var binderObject = new GameObject("Fire Button Binder");
            var binder = binderObject.AddComponent<WeaponFireButtonBinder>();
            var binderSerialized = new SerializedObject(binder);
            binderSerialized.FindProperty("fireButton").objectReferenceValue = fireButton;
            binderSerialized.FindProperty("weapon").objectReferenceValue = weapon;
            binderSerialized.ApplyModifiedPropertiesWithoutUndo();

            var reloadButton = BuildActionButton(canvas.transform, "RECARREGAR", new Vector2(-300f, 90f), new Color(0.12f, 0.25f, 0.42f, 0.92f));
            var reloadBinderObject = new GameObject("Reload Button Binder");
            var reloadBinder = reloadBinderObject.AddComponent<WeaponReloadButtonBinder>();
            var reloadBinderSerialized = new SerializedObject(reloadBinder);
            reloadBinderSerialized.FindProperty("reloadButton").objectReferenceValue = reloadButton;
            reloadBinderSerialized.FindProperty("weapon").objectReferenceValue = weapon;
            reloadBinderSerialized.ApplyModifiedPropertiesWithoutUndo();

            var wavesObject = new GameObject("Combat Wave Spawner");
            var waves = wavesObject.AddComponent<CombatWaveSpawner>();
            var wavesSerialized = new SerializedObject(waves);
            wavesSerialized.FindProperty("playerCamera").objectReferenceValue = camera;
            wavesSerialized.ApplyModifiedPropertiesWithoutUndo();

            var hudObject = new GameObject("Combat HUD Controller");
            var hud = hudObject.AddComponent<CombatHUDController>();
            var hudSerialized = new SerializedObject(hud);
            hudSerialized.FindProperty("weapon").objectReferenceValue = weapon;
            hudSerialized.FindProperty("waves").objectReferenceValue = waves;
            hudSerialized.FindProperty("ammoText").objectReferenceValue = BuildHudText(canvas.transform, "Ammo", new Vector2(0f, -70f), new Vector2(520f, 55f), 26);
            hudSerialized.FindProperty("scoreText").objectReferenceValue = BuildHudText(canvas.transform, "Score", new Vector2(-330f, -20f), new Vector2(360f, 55f), 24);
            hudSerialized.FindProperty("waveText").objectReferenceValue = BuildHudText(canvas.transform, "Wave", new Vector2(0f, 820f), new Vector2(900f, 55f), 25);
            hudSerialized.FindProperty("statusText").objectReferenceValue = BuildHudText(canvas.transform, "Status", new Vector2(0f, 760f), new Vector2(500f, 45f), 20);
            hudSerialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new System.InvalidOperationException("Failed to save generated AR combat scene: " + ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();

            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            Debug.Log("AR Combat REV 0.4 AR FPS scene generated. The live camera environment is the play space; no artificial map is created.");
        }

        private static GameObject BuildWeaponVisual(Transform camera)
        {
            var root = new GameObject("Virtual Rifle");
            root.transform.SetParent(camera, false);
            root.transform.localPosition = new Vector3(0.23f, -0.19f, 0.48f);
            root.transform.localRotation = Quaternion.Euler(0f, -4f, 0f);

            CreatePart(root.transform, "Receiver", PrimitiveType.Cube,
                new Vector3(0f, 0f, 0f), new Vector3(0.12f, 0.11f, 0.34f), new Color(0.12f, 0.14f, 0.16f));
            CreatePart(root.transform, "Barrel", PrimitiveType.Cylinder,
                new Vector3(0f, 0.015f, 0.27f), new Vector3(0.025f, 0.19f, 0.025f), new Color(0.08f, 0.09f, 0.1f),
                Quaternion.Euler(90f, 0f, 0f));
            CreatePart(root.transform, "Handguard", PrimitiveType.Cube,
                new Vector3(0f, 0.005f, 0.19f), new Vector3(0.09f, 0.075f, 0.2f), new Color(0.18f, 0.2f, 0.21f));
            CreatePart(root.transform, "Grip", PrimitiveType.Cube,
                new Vector3(0f, -0.105f, -0.045f), new Vector3(0.065f, 0.13f, 0.075f), new Color(0.09f, 0.1f, 0.11f),
                Quaternion.Euler(-12f, 0f, 0f));
            CreatePart(root.transform, "Stock", PrimitiveType.Cube,
                new Vector3(0f, -0.005f, -0.22f), new Vector3(0.1f, 0.09f, 0.15f), new Color(0.13f, 0.15f, 0.16f));

            var muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(root.transform, false);
            muzzle.transform.localPosition = new Vector3(0f, 0.015f, 0.39f);
            return root;
        }

        private static GameObject CreatePart(Transform parent, string name, PrimitiveType type,
            Vector3 position, Vector3 scale, Color color, Quaternion? rotation = null)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            if (rotation.HasValue)
                part.transform.localRotation = rotation.Value;

            var collider = part.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);

            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Standard")) { color = color };
            return part;
        }

        private static void BuildWaveSpawner(Camera camera)
        {
            var wavesObject = new GameObject("Combat Wave Spawner");
            var waves = wavesObject.AddComponent<CombatWaveSpawner>();
            var serialized = new SerializedObject(waves);
            serialized.FindProperty("playerCamera").objectReferenceValue = camera;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Text BuildHudText(Transform parent, string name, Vector2 position, Vector2 size, int fontSize)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var text = obj.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static Button BuildActionButton(Transform parent, string caption, Vector2 position, Color color)
        {
            var obj = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(210f, 110f);
            obj.GetComponent<Image>().color = color;
            var labelObj = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObj.transform.SetParent(obj.transform, false);
            var labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
            var label = labelObj.GetComponent<Text>();
            label.text = caption;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 25;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            return obj.GetComponent<Button>();
        }

        private static void BuildReticle(Transform parent)
        {
            var reticle = new GameObject("Center Reticle", typeof(RectTransform), typeof(Text));
            reticle.transform.SetParent(parent, false);
            var rect = reticle.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(80f, 80f);

            var text = reticle.GetComponent<Text>();
            text.text = "+";
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf" );
            text.fontSize = 54;
            text.color = Color.white;
            text.raycastTarget = false;
        }

        private static Button BuildFireButton(Transform parent)
        {
            var buttonObject = new GameObject("FIRE", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-64f, 90f);
            rect.sizeDelta = new Vector2(210f, 150f);

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.72f, 0.08f, 0.08f, 0.88f);

            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;

            var label = labelObject.GetComponent<Text>();
            label.text = "DISPARAR";
            label.alignment = TextAnchor.MiddleCenter;
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 34;
            label.fontStyle = FontStyle.Bold;
            label.color = Color.white;
            label.raycastTarget = false;

            return buttonObject.GetComponent<Button>();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folder = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            if (!string.IsNullOrEmpty(parent))
                AssetDatabase.CreateFolder(parent, folder);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == scenePath))
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif