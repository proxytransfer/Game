#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

namespace ARCombat.Editor
{
    /// <summary>CI entry point: creates the playable AR scene, configures ARCore startup and builds an Android APK.</summary>
    public static class ARCombatCIBuilder
    {
        private const string ArCoreLoaderType = "UnityEngine.XR.ARCore.ARCoreLoader";
        private const string PackageIdentifier = "com.proxytransfer.arcombat";

        public static void BuildAndroid()
        {
            try
            {
                PrepareForUnityBuildAutomation();

                string[] scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray();

                string outputDirectory = Path.GetFullPath("build/Android");
                Directory.CreateDirectory(outputDirectory);
                string apkPath = Path.Combine(outputDirectory, "ARCombat.apk");

                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = apkPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                Debug.Log("REV 0.5: starting Android IL2CPP/ARM64 APK build at " + apkPath);
                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException(
                        "Android build failed: " + report.summary.result +
                        " | errors=" + report.summary.totalErrors +
                        " | warnings=" + report.summary.totalWarnings);

                if (!File.Exists(apkPath) || new FileInfo(apkPath).Length == 0)
                    throw new InvalidOperationException("Unity reported success but the APK is missing or empty.");

                Debug.Log("REV 0.5 APK BUILD SUCCEEDED: " + apkPath +
                    " (" + report.summary.totalSize + " bytes).");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        /// <summary>Prepares Android settings and generates the scene for Unity Build Automation.</summary>
        public static void PrepareForUnityBuildAutomation()
        {
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Unity could not switch the active build target to Android.");

            ConfigureAndroidPlayer();
            ConfigureAutomaticArCoreStartup();
            ARCombatSceneBuilder.BuildSceneForCI();

            bool sceneEnabled = EditorBuildSettings.scenes.Any(
                scene => scene.enabled && scene.path == "Assets/Scenes/ARCombat.unity");
            if (!sceneEnabled)
                throw new InvalidOperationException("The generated ARCombat scene is missing from Android Build Settings.");

            Debug.Log("REV 0.5 UBA pre-export preparation completed: Android, ARM64, IL2CPP, ARCore and ARCombat scene.");
        }

        private static void ConfigureAndroidPlayer()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageIdentifier);
            PlayerSettings.productName = "AR Combat";
            PlayerSettings.companyName = "ProxyTransfer";
            PlayerSettings.bundleVersion = "0.5.0";
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetPropertyInt("activeInputHandler", 1, BuildTargetGroup.Android);
            Debug.Log("REV 0.5 Android player settings configured: ARM64, IL2CPP, Input System.");
        }

        private static void ConfigureAutomaticArCoreStartup()
        {
            const BuildTargetGroup group = BuildTargetGroup.Android;
            XRGeneralSettingsPerBuildTarget perTarget = null;
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out perTarget);

            if (perTarget == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:XRGeneralSettingsPerBuildTarget");
                if (guids.Length > 1)
                    throw new InvalidOperationException("Multiple XRGeneralSettingsPerBuildTarget assets found; refusing to choose one implicitly.");

                if (guids.Length == 1)
                    perTarget = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(
                        AssetDatabase.GUIDToAssetPath(guids[0]));
                else
                {
                    EnsureFolder("Assets/XR/Settings");
                    perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                    AssetDatabase.CreateAsset(perTarget, "Assets/XR/Settings/XRGeneralSettingsPerBuildTarget.asset");
                }

                if (perTarget == null)
                    throw new InvalidOperationException("Could not create or load XR settings container.");

                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
            }

            if (!perTarget.HasSettingsForBuildTarget(group))
                perTarget.CreateDefaultSettingsForBuildTarget(group);
            if (!perTarget.HasManagerSettingsForBuildTarget(group))
                perTarget.CreateDefaultManagerSettingsForBuildTarget(group);

            XRGeneralSettings general = perTarget.SettingsForBuildTarget(group);
            if (general == null || general.Manager == null)
                throw new InvalidOperationException("Android XR General Settings or XR Manager could not be initialized.");

            general.InitManagerOnStart = true;

            bool loaderAssigned = general.Manager.activeLoaders.Any(
                loader => loader != null && loader.GetType().FullName == ArCoreLoaderType);

            if (!loaderAssigned &&
                !XRPackageMetadataStore.AssignLoader(general.Manager, ArCoreLoaderType, group))
                throw new InvalidOperationException("XR Plug-in Management could not assign the ARCore loader.");

            loaderAssigned = general.Manager.activeLoaders.Any(
                loader => loader != null && loader.GetType().FullName == ArCoreLoaderType);

            if (!loaderAssigned)
                throw new InvalidOperationException("ARCore loader assignment did not persist in Android XR settings.");

            EditorUtility.SetDirty(general);
            EditorUtility.SetDirty(general.Manager);
            EditorUtility.SetDirty(perTarget);
            AssetDatabase.SaveAssets();

            Debug.Log("REV 0.5 ARCore loader assigned for Android; XR initialization on application startup enabled.");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folder = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            if (!string.IsNullOrEmpty(parent))
                AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
#endif
