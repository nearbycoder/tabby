# Game 1.0.0 and web player 1.0.1 test report

## Simulation and assets

The standalone C# suite ran 283,508 checks, including sprite bounds and names, all 120 movement and special-ability pairs, every toy at ranks 1, 4 and 7, all 50 individual evolution tricks, purchases, rerolls, inventory limits, profile unlocks, pounce timing and district progression. A clean source export passed the same suite and produced a working Unity player.

The endurance run used invulnerability to exercise later districts independently of player skill. It lasted 1,552 game seconds and reached wave 47 and level 126, including 15 boss wins. Normal runs use damage, death and the selected outfit’s perks. The test steering script and the endurance aid live in the test suite.

## Player coverage

| Player | Checks performed |
| --- | --- |
| macOS | Apple silicon, Metal. QA captures at wide, square and tall sizes. Verified Intel and ARM64 slices, checked the signature and started the extracted release app. |
| Windows | x86-64 player under Wine 11 on Apple silicon, Vulkan. Captured 23 game states and started the extracted release executable. |
| Linux | Ubuntu 24.04 x86-64 in a QEMU virtual machine, X11 and software OpenGL. Verified 23 game states from the title through play, a boss, the market, later districts and results. |
| Android | ARM64 Android 16 emulator. Signed release install, save, update over an earlier signed build, continue, level up and pause. |
| iOS | Apple silicon iPhone 17 simulator. Touch drag, pounce, pause, rotate, restart and continue. Launched the app from the simulator download. Compiled and inspected the separate unsigned ARM64 device build. |
| WebGL | Chromium, WebGL 2. Keyboard, mouse, full screen, choices, saves, restart, touch in two orientations, simultaneous touch controls, simulated standard gamepad, persistent button remapping and a Web Audio output meter. |
| Mobile web | Safari on iPhone 17 Simulator, including a fresh install from Share → Add to Home Screen. Android System WebView 133 on the Android 16 emulator. Checked touch controls, upgrades, pause and rotation. |
| Website | Thirteen viewport sizes, all 182 gallery entries, individual rank-four descriptions, keyboard navigation, installation and controls dialogs, soundtrack and gameplay video. |

The native Windows checks used Wine. The phone checks used simulators and emulators. Controller input used a simulated standard gamepad. Performance on physical mobile hardware, physical controllers, Intel Macs and native Windows machines remains unverified. The macOS app is ad hoc signed. The device IPA needs signing and provisioning. This release has no App Store or TestFlight listing.

## Public game

The browser test played from the public URL with ordinary inputs and no invulnerability. It picked Jingle Bell, beat Lord Ramen and reached the market with 93 tickets. A Neon Ribbon upgrade left 78 tickets, a reroll left 70, and the next shift segment opened on wave 4 in Sugar Wharf. A separate run in Chromium saved the shift, disabled network access, reloaded the page and resumed play from the offline cache.

On the public 1.0.1 web player the test again beat Lord Ramen. Buying two Moon Pearl ranks cost 20 of the 100 available tickets, and a reroll cost another eight. The test reached Sugar Wharf at level 11 with rank-six Moon Pearl and 72 tickets.

On a fresh iPhone simulator, the Safari test started a shift, dragged to move, pounced, paused, rotated to landscape and back, then saved and returned to the title with Continue available. The Home Screen game launched without the browser bars, advanced to level 2, upgraded Lucky Fish and stayed paused across five rotations.

## Web player update

In the first web player, Android WebView on an emulator could stretch a portrait frame after rotating a paused game. The canvas dimensions changed, but the graphics driver reported an empty drawing buffer. The updated player requests a WebGL 2 context without the unused depth and stencil attachments. The game draws its sprites in order. In a local Android WebView test with the exported player, all 41 orientation changes kept the drawing buffer nonempty. The Chromium tests also check that the canvas and its drawing buffer have the same dimensions after rotation.

On the public site, Android WebView kept the paused run visible through 16 rotations and resumed in landscape. In a persistent Chromium profile, the offline cache updated from 1.0.0 to 1.0.1 and the saved shift continued. An independent test loaded 1.0.1 online and then played offline. The publication check matched 35 files and both directory URLs to the site export. All eight public packages and the checksum file matched the local release.

Chromium with software rendering can log texture format probes and audio length requests while Unity is loading. After loading, the audio meter confirmed both looping tracks and short effects with nonzero output. On one iOS simulator session a generic script alert appeared when opening the share sheet. The same share action and five subsequent rotations completed normally. No repeatable trigger was found.

## Repeating checks

See [Build.md](Build.md) for commands. The [simulation suite](../Tests/Simulation.cs) and [trick checks](../Tests/Tricks.cs) run without launching the editor. Each browser suite creates a fresh profile. Only the QA desktop players include scripted capture code.
