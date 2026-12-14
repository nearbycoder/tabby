# Build and test

The Unity project is in `Game/`. Use **6000.3.29f1** with the modules for your desired platforms. The checked-in game includes its art, catalogs, scene, audio and shaders. To try it in the editor, open `Assets/Scenes/NightShift.unity` and press Play. If necessary, choose **Night Shift → Prepare project** to register the scene and set the product and platform defaults.

Run the examples from the root of the repository. The shell scripts use the default macOS Unity Hub locations. Set `UNITY` to the editor executable and `MONO_BIN` to the directory containing Unity’s Mono tools if you installed them elsewhere. The scripts write to `Builds/` and `Release/`. Run only one Unity build at a time for a given project.

## Choose a player

```sh
Tools/unity.sh StandaloneOSX Build.Player
Tools/unity.sh Win64 Build.Player
Tools/unity.sh Linux64 Build.Player
Tools/unity.sh WebGL Build.Player
node Tools/export-site.mjs
```

The macOS app is universal. Windows and Linux target x86-64. The WebGL command builds the Unity runtime in `Builds/Web/Build/`. The Node command assembles the marketing site and the custom player in `Builds/Pages/`, copies the runtime into the local site, and stamps the offline cache with a content hash. Publish the **contents** of `Builds/Pages/` to a static HTTPS host. Keep `.nojekyll` when publishing to GitHub Pages. Relative assets support a site under a subdirectory. See [Web.txt](Web.txt) for local play.

### Android

Install the Unity Android module with the bundled SDK, NDK and OpenJDK. The release targets ARM64, API 36 and a minimum of API 25. Run `Tools/build-android.sh`. If you use a different Unity installation, set `ANDROID_PLAYER` to its AndroidPlayer directory. Override the bundled `apksigner` path with `APKSIGNER` if needed.

On the first build, the helper creates a private signing key and passphrase under `~/.config/gizmos-night-shift/signing/` or a directory you specify via `NIGHT_SHIFT_SIGNING`. Keep both files outside the repository, store a private backup, and use the same key for future updates. A new key creates a separately signed build that cannot update an installation from another key. Only the resulting APK goes into the release.

### iOS

Build on a Mac with Xcode, a matching iOS SDK and Unity’s iOS support module.

```sh
Tools/unity.sh iOS Build.Simulator
Tools/build-xcode.sh simulator
Tools/unity.sh iOS Build.Player
Tools/build-xcode.sh device
```

The simulator target is ARM64. The device target requires iOS 15 or later. The device build script deliberately leaves distribution signing to the app owner. Open `Builds/iOS/Unity-iPhone.xcodeproj` in Xcode, choose the appropriate team, set your own app ID if you are building a fork, and use an authorized distribution method. See [Apple’s distribution guide](https://developer.apple.com/documentation/xcode/distributing-your-app-for-beta-testing-and-releases). An unsigned IPA cannot be installed directly on an ordinary iPhone.

### All downloads

`Tools/build-all.sh` runs the simulation suite and builds all six platforms including the separate simulator player. `Tools/package.sh` can repackage the existing outputs. On the release host these scripts use macOS, Xcode, Unity’s platform modules, Node 22 or later, OpenSSL, rsync, zip and libarchive tar. The release scripts do not publish to a store or a remote repository. The Mac build receives Unity’s ad hoc signature. See [Apple’s notarization guide](https://developer.apple.com/documentation/security/notarizing-macos-software-before-distribution/) for public Developer ID distribution.

Verify downloads in the directory containing all eight artifacts and the checksum file.

```sh
shasum -a 256 -c SHA256SUMS.txt
```

For a change limited to the HTML player, `Tools/package.sh --web-only` starts with the previous verified downloads in `Release/` and the Unity runtime in `Builds/Web/`. It regenerates the site, the Web ZIP and the manifest. The seven other packages keep their original checksums.

## Refreshing original assets

Use Node 22.15 or later for the small rasterizer and synthesis tools. The image sheets and their prompts are checked in. The Unity editor packs the source images using its own texture reader.

```sh
node Tools/art/build.mjs
node Tools/sound.mjs
Tools/unity.sh StandaloneOSX ArtPipeline.Bake
Tools/site-art.sh
```

The first command generates the illustrated game’s companion pixel atlas, the toy catalog, spirit notes and animated cat sheets. The second synthesizes 25 WAV files. The Unity command packs the detailed icons and ten district backgrounds. The last command uses `cwebp` to refresh the website and rebuilds the collections from game data.

To make the gameplay reel, run `Tools/reel.sh` on a Mac with FFmpeg. A separate QA-only player drives a seeded run at fixed game steps and captures a montage. `Tools/reel-audio.mjs` mixes the music and sound effects against recorded event times. No third-party gameplay footage is used. To update the poster, run `Tests/capture.sh 1600 900 release-shots` after the QA build and run `Tools/site-art.sh` again.

## Testing

```sh
Tests/simulation.sh
Tests/balance.sh 210 5
Tools/unity.sh StandaloneOSX Build.TestPlayer
Tests/capture.sh 1600 900 landscape
Tests/capture.sh 780 1650 portrait
```

`Build.TestPlayer` adds the `NIGHTSHIFT_QA` symbol for that build only. A player built with `Build.Player` has no capture options. The Linux and Windows QA players also support `--night-capture` followed by a writable output directory. On a Linux desktop with Xvfb, xdotool and scrot, `Tests/linux-player.sh Builds/Linux` is a short launch and input check.

After building WebGL and exporting the site, run these browser tests in Chrome or Chromium. Set `CHROME_PATH` if your browser is in a nonstandard location.

```sh
cd Tests/web
npm ci
npm test
node shift.mjs
SITE_URL=https://nearbycoder.github.io/tabby/ npm run test:offline
```

Local tests serve disk files to an isolated browser using Playwright request routing. Setting `SITE_URL` to a deployed website with a trailing slash runs the same tests over the network. The offline check requires a secure deployed origin. `shift.mjs` uses ordinary inputs and randomized game rolls, so the test player can lose a run.

### Mobile interaction tests

On Apple silicon, use Xcode with an installed iOS runtime that supports the iPhone 17. Each command creates its own simulator with empty storage and removes it on exit. The native check uses the simulator player built above. The Safari check opens the deployed game and requires a network connection.

```sh
Tests/ios.sh
GIZMO_WEB_QA=1 Tests/ios.sh
```

Set `GIZMO_IOS_RUNTIME` to a simulator runtime identifier if you have several installed. Set `SITE_URL` to another site root with a trailing slash to test a different web deployment. The runner uses Ruby and installs the Xcodeproj gem into the ignored build directory. Review its screen attachments in `Builds/iOS-uitest/`. For Android testing, source `Tests/android-env.sh` in a Bash shell to use a separate emulator directory.

### Public release checks

After deploying, keep the exact export in `Builds/Pages/`. Run `node Tests/published.mjs` from the repository root to compare SHA-256 digests for every published file and both directory URLs with the local files. Set `SITE_URL` to override the default site. Rebuilding the Unity player can change its bytes, even from the same source.

Use `node Tests/published.mjs --downloads` to also check the links on the site, compare the published checksum manifest with `Release/SHA256SUMS.txt`, and stream and verify all eight GitHub downloads. This transfers about 400 MB including the website.
