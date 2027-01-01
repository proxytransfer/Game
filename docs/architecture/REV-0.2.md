# REV 0.2 — AR Scene, HUD and Physical Depth Gate

## Objective

Turn the REV 0.1 scripts into a reproducible Unity scene with a live AR camera rig, a first-person weapon model, center reticle, touch fire button, a local damageable test target, and an ARCore environment-depth shot gate.

## Preserved

- REV 0.1 damage contract and target health implementation.
- REV 0.1 hitscan weapon core and event surface.
- AR session diagnostics.
- Unity 6 + AR Foundation + ARCore architecture.
- GitHub repository history.

## Added

- `ARDepthCapabilityProbe`: requests environment depth and reports provider support.
- `ARDepthShotValidator`: samples the center of ARCore's CPU environment-depth image when firing. It compares camera-forward depth against the virtual hit distance and blocks the virtual hit when a closer real surface is detected.
- `WeaponFireButtonBinder`: wires the HUD button to the weapon.
- `ARCombatSceneBuilder`: Unity Editor menu command that creates and saves a configured test scene.
- UGUI and Input System package dependencies.

## Scene generation

1. Open the repository root in Unity Hub using Unity 6.
2. Wait for Package Manager resolution and script compilation.
3. In Project Settings > Player > Active Input Handling, select **Input System Package (New)**. The scene uses TrackedPoseDriver and InputSystemUIInputModule; do not select the legacy-only input backend.
4. Select **AR Combat > Build REV 0.2 Test Scene**.
5. In Project Settings > XR Plug-in Management > Android, enable ARCore.
6. Set Android as the active build platform and confirm camera permission is enabled.
7. Build and install on an ARCore-supported device.

The editor builder creates:
- AR Session + AR Input Manager and XR Origin hierarchy.
- AR camera, ARCameraManager, ARCameraBackground and AROcclusionManager.
- TrackedPoseDriver for the mobile camera pose.
- Input System UI Input Module with its default touch actions.
- Environment-depth request and capability diagnostics.
- Virtual rifle assembled from primitive meshes, center reticle, fire button and test target.
- Scene entry in Build Settings.

## Physical-depth shot gate

The depth validator reads the center pixel from the latest CPU environment-depth image. It supports `DepthFloat32` and `DepthUint16` formats. The depth value is camera-forward Z in meters, not Euclidean ray length. The first implementation is intentionally limited to center-screen hits and applies a configurable 12 cm margin.

If depth is unsupported, unavailable, invalid or outside the configured range, the validator does not block the virtual hit. This keeps local virtual-target testing available but does not claim physical occlusion on unsupported devices.

Rendering occlusion and shot occlusion are different:
- AROcclusionManager enables real-world depth to occlude rendered virtual geometry where supported.
- ARDepthShotValidator explicitly tests whether a real surface is closer than a virtual target at the reticle.

## Known limitations

- The first-person weapon is a procedural primitive placeholder, not a production weapon asset.
- The test target is virtual and stationary.
- Center-pixel depth sampling is a first validation path; production needs confidence filtering, orientation-aware UV mapping, spatial neighborhood sampling and profiling.
- CPU depth acquisition occurs on each shot; performance must be measured on target devices.
- ARCore depth support varies by device. A device may support ARCore tracking but not environment depth.
- No multiplayer, real-player detection, accounts, or match persistence in this revision.

## Configuration note\n\nThe generated EventSystem uses the Input System UI module and the camera uses TrackedPoseDriver. Set Active Input Handling to Input System Package (New) before generating/building. Configure ARCore as the Android XR provider in XR Plug-in Management.\n\n## Validation status

**Committed to GitHub:** source and scene generator.
**Unity Editor compilation:** pending execution in Unity.
**Generated scene:** pending execution of the Editor menu command.
**Android APK:** not built in this environment.
**Physical camera/depth test:** pending supported Android device.

Do not mark REV 0.2 accepted until the Editor script runs, the scene is generated, Android build succeeds, and the physical-depth shot test is recorded on hardware.