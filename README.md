# VibeTunes for Windows

[![GitHub Release](https://img.shields.io/github/v/release/ayantikmallick-arch/VibetunesWindows?color=1ed760&style=flat-square)](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest)
[![Platform: Windows 10/11](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078d4?style=flat-square&logo=windows&logoColor=white)](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest)

**VibeTunes Desktop** is the official Windows application for VibeTunes — powered by Microsoft Edge WebView2 and .NET 8 with a dark native title bar, instant startup, synced lyrics, AI Mood DJ, and artist profiles.

---

## Download

* **Windows Installer Setup Wizard (Recommended, v1.2.8):** [Download `VibeTunesSetup.exe`](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest/download/VibeTunesSetup.exe)
* **Portable Zip / Direct App (v1.2.8):** [Download `VibeTunes-Windows-v1.2.8.zip`](https://github.com/ayantikmallick-arch/VibetunesWindows/releases/latest/download/VibeTunes-Windows-v1.2.8.zip)
* **All Releases:** [View Releases](https://github.com/ayantikmallick-arch/VibetunesWindows/releases)
* **Android APK & Web Repo:** [ayantikmallick-arch/Vibetunes](https://github.com/ayantikmallick-arch/Vibetunes)

---

## What's New in v1.2.8

- **Browser-Based Google & Phone OTP Sign-In:** Both Google Sign-In and Phone OTP open in your default browser and redirect cleanly back into VibeTunes Desktop via the local callback.
- **Native App & Installer Icon:** Added a multi-size VibeTunes icon to `VibeTunes.exe` and `VibeTunesSetup.exe`.
- **Fast & Accurate Stream Resolution:** Parallel JioSaavn, Gaana, and YouTube Music resolution with non-blocking early exit, in-flight deduplication, and strict title/artist/version matching so every click plays the exact track you chose.
- **Native-Style YouTube Playback & Queue Fixes:** Synced frontend YouTube player bar/lyrics/history integration, race-free search pre-warming, and non-wrapping queue playback.

---

## Features

- **Full Windows Setup Wizard (`VibeTunesSetup.exe`):** Choose install location, create Desktop & Start Menu shortcuts, register Windows Installed Apps uninstaller, and launch VibeTunes automatically.
- **Browser-Based Google Sign-In:** Clicking Sign in with Google opens your default web browser (`Chrome`/`Edge`) and seamlessly returns your authenticated session to VibeTunes Desktop via a local callback.
- **Spotify-Style Recent Searches & Artist Profiles:** Browse recently played songs and searched artists, open any Artist Profile, and play their tracks sequentially.
- **Rotato AI Mood DJ & Synced Lyrics:** Instant AI playlists and real-time synced lyrics via LRCLIB + Lyrica.
- **User-Controlled Resume:** Restores your last played song paused on launch until you click Play.

---

## Build from Source

Requirements: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows.

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\dist
```
