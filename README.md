# VibeTunes for Windows

[![GitHub Release](https://img.shields.io/github/v/release/ayantikmallick-arch/VibetunesWindows?color=1ed760&style=flat-square)](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest)
[![Platform: Windows 10/11](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078d4?style=flat-square&logo=windows&logoColor=white)](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest)

**VibeTunes Desktop** is the official Windows application for VibeTunes — powered by Microsoft Edge WebView2 and .NET 8 with a dark native title bar, instant startup, synced lyrics, AI Mood DJ, artist profiles, and **Cross-Device Remote Control**.

---

## Download

* **Direct Windows Executable Download (Latest v1.2.1):** [Download `VibeTunes.exe`](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest/download/VibeTunes.exe)
* **All Releases:** [View Releases](https://github.com/ayantikmallick-arch/VibetunesWindows/releases)
* **Android APK & Web Repo:** [ayantikmallick-arch/Vibetunes](https://github.com/ayantikmallick-arch/Vibetunes)

---

## Features

- **Standalone Windows App (`VibeTunes.exe`):** Runs on Windows 10 / 11 (x64) with zero manual runtime setup.
- **Cross-Device Control (Phone ↔ PC ↔ Web):** Sign in with the same email on Android, Windows, and Web to see all active devices under the **Devices** pill and remotely play, pause, skip, or cast your current track to any device.
- **Spotify-Style Recent Searches & Artist Profiles:** Browse recently played songs and searched artists, open any Artist Profile, and play their tracks sequentially.
- **Rotato AI Mood DJ & Synced Lyrics:** Instant AI playlists and real-time synced lyrics via LRCLIB + Lyrica.
- **User-Controlled Resume:** Restores your last played song paused on launch until you click Play.

---

## Build from Source

Requirements: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows.

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\dist
```
