# Desktop Call Recorder (Domit) — Decompiled & Deobfuscated Source

## What is this?

This repository contains the **decompiled and partially deobfuscated** source code of **Desktop Call Recorder** by [Domit](https://www.intechphone.com/) (version 2.23.1.0). The original application is a commercial Windows desktop program that automatically records VoIP calls from WhatsApp, Telegram, Viber, Microsoft Teams, Zoom, Google Meet, Webex, and other applications.

The original `.exe` was decompiled using **ILSpy** (it is a .NET 4.7.2 / WPF application written in C#), and then the obfuscated identifiers were renamed to human-readable names using contextual analysis.

## Why is this here?

This code is published **for educational and research purposes only** — to study how desktop call recording software works under the hood:

- How it detects active calls (audio session monitoring via Windows Core Audio API)
- How it captures both microphone and speaker audio simultaneously
- How it encodes audio to MP3/AAC in real-time
- How it uses COM interfaces (`IAudioSessionManager2`, `IAudioSessionNotification`, `IAudioMeterInformation`)
- How it monitors target processes (WhatsApp, Telegram, etc.)
- How the WPF/MVVM architecture is structured with ReactiveUI

## Tech Stack

| Component | Technology |
|---|---|
| Language | C# (.NET Framework 4.7.2) |
| UI Framework | WPF (Windows Presentation Foundation) |
| MVVM | ReactiveUI + ReactiveObject |
| Audio Capture | Windows Core Audio API (WASAPI) via COM |
| Audio Encoding | LAME MP3, AAC (via AudioStreamer) |
| Database | SQLite via Entity Framework Core |
| Installer | Squirrel for Windows |
| Obfuscator | Unknown (Unicode character obfuscation) |

## Project Structure

```
├── src/                          # Core application logic (deobfuscated)
│   ├── DesktopCallRecorder_Main.cs   # Main file (~30K lines) — all core classes
│   ├── App.cs                        # Application entry point
│   ├── MainWindow.cs                 # Main window (WPF)
│   ├── SettingsEditWindow.cs         # Settings editor window
│   ├── SettingsView.cs               # Settings view
│   ├── RecordingsListView.cs         # Recordings list view
│   ├── CurrentRecordingView.cs       # Active recording view
│   ├── AutoHideWindow.cs             # Auto-hide window behavior
│   ├── BugReportWindow.cs            # Bug report dialog
│   ├── FairUsageView.cs              # Fair usage / free tier limits
│   ├── FolderAccessView.cs           # Folder access permissions
│   ├── HelpView.cs                   # Help view
│   ├── LicenseWindow.cs              # License activation
│   ├── MenuView.cs                   # Menu view
│   ├── NotificationsListView.cs      # Notifications list
│   ├── ManualRecordingControlsView.cs # Manual recording controls
│   ├── PasswordConfirmationDialog.cs  # Stealth mode password confirm
│   └── PasswordPromptDialog.cs        # Stealth mode password prompt
│
├── ViewModels/                   # MVVM ViewModels (not obfuscated)
│   ├── MainViewModel.cs
│   ├── SettingsViewModel.cs
│   ├── SettingsEditViewModel.cs
│   ├── RecordingViewModel.cs
│   ├── RecordingsListViewModel.cs
│   ├── CurrentRecordingViewModel.cs
│   ├── ManualRecordingControlsViewModel.cs
│   ├── MenuViewModel.cs
│   ├── LicenseViewModel.cs
│   ├── BugReportViewModel.cs
│   ├── FairUsageViewModel.cs
│   ├── FolderAccessViewModel.cs
│   ├── NotificationViewModel.cs
│   ├── NotificationsListViewModel.cs
│   └── RenewAlertViewModel.cs
│
├── Models/                       # Data models (not obfuscated)
│   ├── Recording.cs                  # Recording entity (SQLite)
│   └── NotificationHideStatus.cs
│
├── Views/                        # WPF Views (not obfuscated)
│   ├── RecordingView.cs
│   └── NotificationView.cs
│
├── Audio/                        # Audio encoding (not obfuscated)
│   ├── MP3.cs                        # LAME MP3 encoder wrapper
│   ├── ACC.cs                        # AAC encoder
│   ├── LHV1.cs                       # LAME config structure
│   ├── BE_CONFIG.cs                  # Blade encoder config
│   ├── Format.cs                     # Audio format definitions
│   ├── MpegMode.cs                   # MPEG mode enum
│   ├── VBRMETHOD.cs                  # VBR method enum
│   └── LAME_QUALITY_PRESET.cs        # LAME quality presets
│
└── README.md
```

## Key Features Found in the Code

- **Automatic call detection** — monitors audio sessions of target processes via `IAudioSessionManager2`
- **Mixed recording** — captures both microphone input and speaker output into a single file
- **Stealth mode** — hides from tray with password protection
- **Screenshot capture** — takes periodic screenshots of the call window using `PrintWindow` API
- **Echo cancellation** and **audio gain** settings
- **Browser call recording** — supports recording calls from Chrome and Edge (WhatsApp Web, Telegram Web)
- **SQLite database** — stores recording metadata with search and soft-delete
- **Toast notifications** — Windows 10/11 notifications for recording start/stop
- **Fair usage limits** — free tier restrictions (recording duration, number of recordings)
- **Auto-update** — via Squirrel for Windows

## Deobfuscation Status

| Component | Status |
|---|---|
| ViewModels | Fully readable (were not obfuscated) |
| Models | Fully readable (were not obfuscated) |
| Views (XAML codebehind) | Fully readable |
| Audio encoders | Fully readable |
| Core logic (`DesktopCallRecorder_Main.cs`) | **Partially deobfuscated** — class/method names renamed based on context, but some internal variables may still have generic names |

## Disclaimer

This repository is provided **as-is** for educational and research purposes. The original software is the intellectual property of Domit / InTechPhone. This decompilation is intended for studying call recording techniques and Windows audio API usage patterns. Do not use this code for commercial purposes.
