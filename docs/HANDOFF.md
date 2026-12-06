# ResurfVegas handoff

Private, personal Android game: a Subway Surfers-style Las Vegas game. The goal is to match the original 1.56 build (Unity 5.3, 32-bit only) visually and in behaviour, with a Unity 2019 rebuild that ships both ARMv7 (v7a) and ARM64 (v8a). Not for republishing.

## 1. What you need and where it lives

| Item | Where | Use |
|---|---|---|
| This repo (branch `main`) | github.com/akshathgaming198028-cell/resurfvegas | The rebuild. All work goes here. |
| `premiumExport` git tag (commit `c50ae34`) | this repo | The original project as an export. The source to port from. |
| `ExportedProject.zip` (42 MB) | release `premiumExport` | Same export as a zip, for offline use. |
| `The_1.56` release | GitHub release | The original 1.56 APK, the reference build. |
| `build-N` releases | GitHub releases | Our v7a builds, one per push to `main`. |
| `arm64-N` releases | GitHub releases | Our v8a builds, one per manual run. |

### Is the APK enough to port?

No. The APK alone is enough to compare visuals and pull assets, but not to port. It contains compiled Mono code and serialized Unity data. That can be decompiled and extracted (UnityPy works on the split `assets/bin/Data` files), but the shader sources, scene hierarchy, and script structure come out lossy. Use the premium export as the source and the 1.56 APK as the visual reference. The export is the rule-compliant source for "port line by line".

For a 64-bit build of an old version, you do not need the original's Unity 5.3 at all. The rebuild already targets Unity 2019.4 IL2CPP ARM64. The old version is just a commit, so check out that commit and build it.

## 2. Building

Unity version: `2019.4.41f2`, run in CI through `game-ci/unity-builder@v4`.

| Workflow | Trigger | Output |
|---|---|---|
| `.github/workflows/main.yml` | push to `main` (automatic) | ARMv7 Mono APK, release `build-N` |
| `.github/workflows/build-arm64.yml` | manual: `gh workflow run build-arm64.yml --ref <branch-or-tag> -R akshathgaming198028-cell/resurfvegas` | ARM64 IL2CPP APK, release `arm64-N` |
| `.github/workflows/original-signed.yml` | manual | Re-signs the original 1.56 APK with our keystore |

The v8a workflow runs `.github/scripts/patch_arm64.py` on the checkout (CI only, not committed), then `Assets/Editor/CIArm64Build.cs` runs the build. It stubs iOS `DllImport __Internal`, disables stripping, and sets the version code from `GITHUB_RUN_NUMBER`. It then zipaligns and signs the APK.

To build an old version as v8a: `gh workflow run build-arm64.yml --ref build-160` (or any tag or branch). The tags `build-41`, `build-159` to `build-161`, and `arm64-5`, `arm64-86` exist.

### Secrets (repo settings, never in files)

- `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`
- `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEYSTORE_PASS`, `ANDROID_KEYALIAS_NAME`, `ANDROID_KEYALIAS_PASS`

The keystore is a JKS, not PKCS12 (Unity's Java rejects PKCS12). Keep the same keystore for every build; a different signature will not install over an existing install.

### Licence limit

CI builds with a Unity Personal licence (`Pro License: NO` in the log). Unity Personal always shows its own splash with a fade. `showUnitySplashScreen: 0` only works with a licence tier that allows hiding it. Removing the splash needs a licence change in the CI secret, not a code change.

## 3. Sandbox limits (for future Claude sessions)

- `gh release list` and GraphQL calls are blocked. Use REST: `gh api repos/akshathgaming198028-cell/resurfvegas/releases`, and for assets `gh api -H "Accept: application/octet-stream" repos/.../releases/assets/<id>`.
- Pushing tags returns 403 through the proxy. Refer to commit SHAs instead.
- The remote reported that the repo moved. The URL used here is `https://github.com/akshathgaming198028-cell/resurfvegas`.

## 4. Rules (set by the owner)

- Never guess or rebuild shaders or data. Port line by line from the premium export or the original APK, or use verified data.
- One change per build. State what the build changes before building. No break-and-revert cycles.
- Investigate against the originals before building.
- Logs come from the owner's PC: `adb logcat -d -s Unity Mono AndroidRuntime`, filtered to the game.
- Don't claim a fix until the owner confirms it on device.
- Test devices: Samsung M56 (ARM64, the main device), Xiaomi Pad 6 tablet (v7a and v8a), Samsung J7 Prime (ARMv7).

## 5. State

Latest commit on `main` at the time of writing: `325d7d5`.

Recent work (2026-12-01, not yet confirmed on device):
- `3a48a1d`: launcher icons per density from the 1.56 APK, landscape rotation allowed, custom `AndroidManifest.xml`, recovered notification plugin (`Assets/Plugins/Android/`, sound `cpush.wav`).
- `c24e179`: keyboard and TV navigation. In-run: arrows/WASD for swipes, Space for the hoverboard, Esc to pause. Menus: arrows/WASD/D-pad to move a focus outline, Enter/Space/centre to press, Esc back.
- `325d7d5`: temporary celebration readout removed; stripe material cached.

Known open items:
1. Splash: needs a licence change (see above).
2. Landscape layout not checked on device. The UI root is in constrained scaling mode.
3. Notifications: the custom manifest is the riskiest change. Check that the game still starts and that the special notification sound plays.
4. Keyboard: menu candidate search runs on each key press. Check frame time on a low-end TV box.
5. Flicker on far environment lines (starts around 10k score). Not fixed. Needs a readout of overlapping meshes and distances.
6. Graphics row icons GraphicsOn/GraphicsOff: the owner is supplying images, 57×45 px white on transparent.
7. Daily event schedule: `LocalEventSchedule` is a stand-in. Verify each weekday's event.
8. Mystery box: flare shows before tap, press effect and lid animation missing, opens on release (originals open on tap). Needs `BOXDBG` logs.
9. M56 high-score screen is missing the white line the tablet shows. Not investigated.
10. Exit dialog at tap-to-play needs a replacement for a native plugin that is not in this repo.
11. Facebook login, ads, update popup, analytics: login and update popup removal not started; ads were disabled in `ScreenAdsManager`.

Older memory notes mention several more fixes (season hunt, limited characters and boards loop, Roller board window, FlyingCarpet shader) with commit SHAs such as `ed9aea1`, `b854865`, `f12b6ee`, `298af78`, and `9eb0eec`. None of those SHAs exist in this repo's current history, so re-verify them before relying on them.
