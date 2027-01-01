# Connect4

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/Connect4/
- Original author(s): Mark Koenig (kroko)
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Connect4 game plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/Connect4-0.4.3.0.mpe1` - install it from MediaPortal
Configuration via *Extensions -> File -> Install package*. The package installs
only `Plugins\windows\Connect4.dll` and the three language files; the
`MyConnect4.xml` layout is maintained by the MediaPortal 1.39 skins (Titan,
DefaultWideHD and the other maintained skins).

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild Connect4/Connect4.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* 0.4.3.0: package cleanup - all `%Skin%` files removed; the package ships only
  the plugin DLL and language files, the skins own `MyConnect4.xml`
* 0.4.1.1: replaced legacy Blue3 `font16` with `TitanLight16` in the Titan skin XML
* window 22031969 opens with a 7x6 board and controls in the MediaPortal 1.39 Titan test client
* package passes release preflight and portable client smoke test

Origin and licence: see `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (Connect4, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![Connect4 - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![Connect4 - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![Connect4 - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![Connect4 - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
