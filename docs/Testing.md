# Version 1.0.0 test report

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
| Website | Thirteen viewport sizes, all 182 gallery entries, individual rank-four descriptions, keyboard navigation, installation and controls dialogs, soundtrack and gameplay video. |

The native Windows checks used Wine. The phone checks used simulators and emulators. Controller input used a simulated standard gamepad. Performance on physical mobile hardware, physical controllers, Intel Macs and native Windows machines remains unverified. The macOS app is ad hoc signed. The device IPA needs signing and provisioning. This release has no App Store or TestFlight listing.

## Repeating checks

See [Build.md](Build.md) for commands. The [simulation suite](../Tests/Simulation.cs) and [trick checks](../Tests/Tricks.cs) run without launching the editor. Each browser suite creates a fresh profile. Only the QA desktop players include scripted capture code.
