<p align="center">
  <a href="#build-and-run">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset=".github/banner-dark.png" />
      <img src=".github/banner.png" alt="Orchard: your Magic Keyboard, Trackpad and Mouse, at home on Windows" width="100%" />
    </picture>
  </a>
</p>

<h1 align="center">Orchard</h1>

<p align="center">
  A fork of <a href="https://github.com/jiaweing/orchard">Orchard</a> with Bluetooth momentum scrolling and gestures for the Lightning Magic Mouse 2 on Windows.
</p>

<p align="center">
  <a href="./LICENSE"><img src="https://shieldcn.dev/badge/License-MIT-09090b.svg?logo=opensourceinitiative&logoColor=white" alt="MIT licence" /></a>
</p>

- **Mac shortcuts**: Command+C, Command+Tab, Command+Space and the top row work like on a Mac, in admin windows too.
- **Globe key**: use globe as Ctrl or Fn on the Magic Keyboard with USB-C, over cable or Bluetooth.
- **Trackpad gestures**: one click installs a Precision Touchpad driver with Mac-style presets.
- **Bluetooth mouse scrolling and gestures**: [OpenMagicMouse](https://github.com/haikieudng-cyber/OpenMagicMouse) adds coasting with deceleration, natural scrolling and configurable gestures for the Lightning Magic Mouse 2.
- **Battery**: every device's level in the tray, and an alert before one runs out.
- **Private**: no account, no telemetry.
- **Updates itself** quietly when installed from an upstream release. Turn it off in About.

## Build and run

Use the .NET 10 SDK on x64 Windows to build this fork. Run these commands from the repository root.

```powershell
dotnet publish src/Orchard -c Release -r win-x64 -o artifacts/orchard
.\artifacts\orchard\Orchard.exe
```

The Bluetooth integration is available in this source build. [Upstream Orchard releases](https://github.com/jiaweing/orchard/releases) ship the original app.

## Set up Bluetooth Magic Mouse scrolling

1. Pair the **Lightning Magic Mouse 2** (product ID `0269`) over Bluetooth.
2. In Orchard, open **Mouse → Set up Bluetooth scrolling** and approve the Windows administrator prompt.
3. Restart Windows when setup finishes. Adjust scrolling and gestures from Orchard's Mouse page.

Setup downloads the official [OpenMagicMouse v2.2.0 release](https://github.com/haikieudng-cyber/OpenMagicMouse/releases/tag/v2.2.0), checks its pinned SHA-256 and installs the background service. Orchard contains the MIT-licensed scrolling and gesture engine. If OpenMagicMouse is already installed, choose **Move mouse controls into Orchard** to reuse your settings and switch to Orchard's tray icon and settings window.

The Bluetooth setup supports the Lightning model on x64 Windows. The USB-C model still requires separate Bluetooth support. See the [driver integration notes](docs/driver-integration.md#magic-mouse-openmagicmouse-bluetooth-background-service-installed-on-request) for its Windows Bluetooth tracing requirements and the experimental direct-USB driver.

<p>
  <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/flyout-dark.png"><img src="docs/images/flyout-light.png" alt="Battery panel" width="31%"></picture>
  <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/devices-dark.png"><img src="docs/images/devices-light.png" alt="Devices tab" width="33%"></picture>
  <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/keyboard-dark.png"><img src="docs/images/keyboard-light.png" alt="Keyboard tab" width="33%"></picture>
</p>

Orchard is an independent project, not affiliated with Apple Inc.
Apple, Magic Keyboard, Magic Trackpad and Magic Mouse are trademarks of Apple Inc.

**Licence**: MIT, see [LICENSE](LICENSE). Building and project notes: [docs/development.md](docs/development.md). What is tested: [docs/status.md](docs/status.md).

**Credits**: the trackpad driver is [MagicTrackpad2ForWindows](https://github.com/vitoplantamura/MagicTrackpad2ForWindows) by Vito Plantamura and Bingxing Wang (GPL-2.0). Bluetooth mouse scrolling and gestures use [OpenMagicMouse](https://github.com/haikieudng-cyber/OpenMagicMouse) by the OpenMagicMouse Contributors ([MIT](src/Orchard/Vendor/OpenMagicMouse/LICENSE)). The app and the website use the [Allo Round](https://allo.joshpuckett.me) font by Josh Puckett (SIL Open Font License 1.1, see [LICENSE-Allo-OFL.txt](src/Orchard/Assets/Fonts/LICENSE-Allo-OFL.txt)).
