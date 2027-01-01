# Helios Changelog

## v1.2.5

- Tray/mode icons now all use the custom lightning-bolt glyph on the dark tile
  with white rim, matching the app icon.

## v1.2.4

- Updated app/tray icon assets to use the new high-res custom icons (bolt app
  icon, leaf Silent/Eco, balance Balanced, rocket Turbo) on the dark tile with
  white rim.

## v1.2.3

- Increased UI icon sizes across the app (mode/GPU buttons 24->32 px, section
  headers 18->22 px, small button icons 14/15 px->18 px, audio tiles 28->34 px)
  so the new high-res icons have better presence.

## v1.2.2

- Replaced the downscaled 256px UI icon PNGs with the original 1024x1024
  transparent source renders (glyphs now fill the canvas instead of sitting
  in a small padded region) and enabled high-quality bitmap interpolation.

## v1.2.1

- Replaced the 15 custom UI icons with freshly generated 256x256 RGBA PNGs
  (transparent background, white line-art with subtle glow) matching the
  supplied reference style, generated via Codex image generation.

## v1.2.0

- UI icons now use the supplied custom icon pack (`ui_icons.zip`) for the
  mode, GPU, fans, display, keyboard, gear, microphone, EQ and battery glyphs.
  PNG glyphs are preferred over SVG fallbacks; unused icons stay on MUI Rounded.
- Added dedicated `fans_power`, `eco`, `standard`, and `ultimate` icon names for
  the main-window buttons.

## v1.1.9

- New app/tray icon assets: monochrome dark tile with white rim and MUI
  Outlined glyphs (Bolt for app icon, leaf/balance/rocket for Silent/Balanced/Turbo).
- Updated `favicon.png`, all tray/mode PNGs, and `install/helios.png`.

## v1.1.8

- Fixed: collapsing the footer now removes the window's 510 px minimum height
  for the collapsed state, so the empty dark region shrinks away instead of
  staying below the System Info toggle.

## v1.1.7

- Changed: the microphone section header now uses the MUI Rounded `MicRounded`
  icon instead of the studio-microphone emoji.

## v1.1.6

- Changed: collapsing the System Info toggle now hides the entire footer
  panel/background bar (Run on Startup, charge, info, version, Updates/Quit),
  leaving only the arrow toggle visible; the window shrinks accordingly.

## v1.1.5

- Replaced the bundled icon set with Material UI (MUI) Rounded icons from
  `@mui/icons-material` (23 base icons + bold header variants).
- Renamed the icon set to `mui-rounded` and made it the default; existing
  `material-symbols` config values fall back to it automatically.
- System Info remains collapsible with MUI Rounded `chevron_right` /
  `expand_more` icons and Google Sans Flex text.

## v1.1.4

- Changed: footer System Info toggle now uses rounded Material Symbols
  `chevron_right` / `expand_more` icons instead of a text chevron, and the
  section uses the Google Sans Flex font.
- Upstream sync for ASUS TUF Gaming A16 FA607NUG (and related hardware):
  - Battery: 60%/80% charge limit steps now enabled for FA607N.
  - Power limits: PPT/NVIDIA limits are re-written after a platform-profile
    switch instead of being skipped by the write cache.
  - Keyboard brightness hotkeys: corrected the swapped KEY_KBDILLUMDOWN/UP
    key codes.
  - NVIDIA: one nvidia-smi query per monitor tick; nvidia-powerd now stops
    immediately when the app starts on battery.
  - Ryzen APU: gfxclk sliders only offered on families that support them;
    saved Tctl temp limit re-applied by the reapply timer; Curve Optimizer
    uses the MP1 mailbox on APUs.
  - USB/HID: idle AURA/LampArray streams close so the keyboard controller
    can runtime-suspend.
  - GPU: install/repair detects the dGPU in Eco mode without an active WMI
    object; Updates window loading text is cleared once results load.

## v1.1.3

- Added: the footer System Info block (model, BIOS, kernel, driver, features)
  is now collapsible via its header; the expanded/collapsed state persists in
  config (`sysinfo_collapsed`).
- Fixed: removed a stale Avalonia 12 trimmer root that emitted an IL2008
  warning on every Native AOT build.
- Fixed: release changelogs now diff against the previous version tag instead
  of always listing the last 20 commits.

## v1.1.2

- Fixed: the live `asus-nb-wmi` PPT registers (PL1/PL2/fPPT) could stay stuck
  at the 5 W Windows table floor while `asus-armoury` held the real per-mode
  value. AMD firmware enforces `min(all limits)`, so on dual-backend kernels the
  CPU was hard-capped to 5 W (~530 MHz under load) regardless of the selected
  mode, fan curve or thermal policy. Every mode apply now re-raises a
  floor-level register to the firmware value, validated against that
  attribute's `min_value`/`max_value` first.
- Fixed: the NVIDIA Vulkan ICD and EGL vendor files could stay hidden after a
  return to Standard mode when the transition ended anywhere other than the
  live Eco -> Standard path (deferred to reboot, failed re-enable, crash).
  Startup now reconciles the files against the real `dgpu_disable` state
  instead of trusting the previous switch, so Vulkan/EGL apps can no longer
  silently lose the dGPU.
- Diagnostics: no longer reads the write-only `kbd_rgb_mode`/`kbd_rgb_state`
  sysfs nodes (two spurious EIO errors per run), and no longer reports a
  `tmpfiles.d` file the app does not install.
- Version metadata bumped to 1.1.2 so the self-update check compares against
  the actual release instead of the 1.0.0 fallback.

## v1.1.0

- English-only build: removed 37 translations and the runtime language switcher
  (smaller binary, no translation maintenance)
- udev rules: always exit successfully when sysfs nodes are absent
  (stops non-zero exit-status noise in the journal)
- Power limits: cache only successful writes so a rejected PPT write stays
  retryable instead of being deduplicated away until restart
- Power limits: made the written-value cache thread-safe (FW-attr watcher race)
- GPU temperature: drop sensor glitch readings at or above 125°C
- Display: skip the modeset when the panel is already at the target refresh rate
- Touchpad-toggle detection: match model prefix instead of substring
- Added XG Mobile PCIe power-management hint in Extra Settings

## v1.0.0 — Initial Release

- Performance mode switching (Silent / Balanced / Turbo) via asusd D-Bus
- 8-point custom fan curve editor for CPU and GPU fans
- GPU mode control (Eco / Standard / Ultimate / Optimized)
- Battery charge limit control
- Keyboard backlight brightness
- Aura RGB keyboard mode and colour
- Live CPU / GPU temperature and fan speed monitoring
- Display refresh rate control and panel overdrive
- Fn-Lock remapping and custom hotkeys
- System tray with quick profile switching
- Automatic mode switching on AC / battery
- Material You theming
- Material Symbols icons
- Native AOT single-binary deployment
- AppImage packaging
