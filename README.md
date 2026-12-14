<p align="center">
  <img src="Site/art/title.webp" width="445" alt="Gizmo’s Night Shift">
</p>

<p align="center">
  <strong><a href="https://nearbycoder.github.io/tabby/play/">Play in your browser</a></strong> ·
  <a href="https://nearbycoder.github.io/tabby/">Website and field guide</a> ·
  <a href="https://github.com/nearbycoder/tabby/releases/latest">Downloads</a> ·
  <a href="https://nearbycoder.github.io/tabby/media/gameplay.mp4">Gameplay video</a>
</p>

Gizmo starts the night as an orange tabby with a bell, a red scarf, and one very lucky fish. When the lanterns light up, the snacks come alive. Weave between dumplings, dodge ice cream, and pounce through the crowd while your toys attack for you.

[![Gizmo collecting gems in a crowd of snack spirits on Lantern Row](Site/media/rooftop.webp)](https://nearbycoder.github.io/tabby/play/)

## Your first shift

1. **Pick a starter.** Start immediately with Lucky Fish or open the toy box to pick any of 50 toys. The field guide lets you choose a starting district.
2. **Keep moving.** Gather blue gems for experience. Pick a toy or perk whenever you level up. Carry six toys and keep ranking them up. Each gains a new attack pattern and a special trick at rank four.
3. **Follow the bells.** Nine bells trigger a rush that pulls in loot and powers up your toys. You keep the bells to spend on new looks, even if the shift ends.
4. **Meet the boss.** Every third wave has a boss. Spend tickets in the night market, then hop to the next roof. After ten districts, the city loops with tougher crowds.

Orange, smoke, cream and cocoa are free. Unlock Sprout, Mochi, Pepper, Miso, Luna, Nova, Ember and Regal for different outfits and perks. The [field guide](https://nearbycoder.github.io/tabby/#spirits) has an illustration and a survival tip for each of the 120 spirits, including the ten bosses.

## Controls

| Input | Move | Pounce | Pause | Menu actions |
| --- | --- | --- | --- | --- |
| Keyboard | WASD or arrows | Space or Shift | P or Esc | Enter selects, Esc goes back, Q/E turn pages |
| Mouse | Hold left toward a destination | Right-click | Click pause | Click a card or button |
| Controller | Left stick | A | Start | A selects, B goes back, bumpers turn pages |
| Touch | Drag on the roof | Tap the double arrow | Tap pause | Tap a card or button |

Choose an upgrade with 1, 2 or 3. R or controller X rerolls. On the web, F toggles full screen where supported. **Settings → Map buttons** lets you reassign controller buttons. You can also switch to smaller pixel sprites, reduce screen motion, hide damage numbers and adjust music and effects separately.

Use **Pause → Save & exit** to keep a shift. The game also saves at checkpoints and on a timer. Progress is local to the app or browser profile. Clearing site storage removes browser progress.

## Where to play

[The full WebGL game](https://nearbycoder.github.io/tabby/play/) needs WebGL 2 and WebAssembly. On a compatible browser, load it online once to populate the offline cache. [Release downloads](https://github.com/nearbycoder/tabby/releases/tag/v1.0.0) include SHA-256 checksums.

| Platform | Package |
| --- | --- |
| macOS | Universal Intel and Apple silicon ZIP. The app uses an ad hoc signature and is not notarized. If macOS blocks it, use the browser player. |
| Windows | 64-bit ZIP. Extract the complete folder before opening `GizmosNightShift.exe`. |
| Linux | x86-64 TAR.GZ. Extract it, then launch `GizmosNightShift.x86_64` alongside its data folder. |
| Android | Signed ARM64 APK, Android 7.1 or later. |
| iPhone and iPad | In Safari, open [the player](https://nearbycoder.github.io/tabby/play/), use Share and select [Add to Home Screen](https://support.apple.com/guide/iphone/turn-a-website-into-an-app-iphea86e5236/ios). The native IPA is unsigned. Installation requires Apple signing and provisioning. A separate Apple silicon Simulator ZIP is available for developers. |
| Self-hosted web | Serve the unzipped player over HTTPS. [Hosting notes](docs/Web.txt) |
| Soundtrack | Five original stereo WAV tracks. |

## Working on the game

Open the **Game** directory in Unity **6000.3.29f1**. Open [NightShift.unity](Game/Assets/Scenes/NightShift.unity) and press Play. The checked-in scene, atlases, catalogs and audio are ready to use.

- [Build and test instructions](docs/Build.md) cover all platforms and the static website.
- [Design notes](docs/Design.md) explain the survival loop and the gameplay research.
- [Art notes](docs/Art.md) cover the sprites, original illustrations and district backgrounds.
- [Test report](docs/Testing.md) lists the devices, compatibility layers and scenarios used for this release.
- [The score generator](Tools/sound.mjs) synthesizes the music and 20 effects from notes and waveforms.

The site self-hosts Jersey 10 and Nunito under their respective [Jersey 10](Site/fonts/Jersey10-OFL.txt) and [Nunito](Site/fonts/Nunito-OFL.txt) SIL Open Font Licenses.
