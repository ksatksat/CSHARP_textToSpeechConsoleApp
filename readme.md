# Text-to-Speech App (C# / Windows SAPI)

A simple, offline text-to-speech console application for Windows built with
C# and the built-in Windows Speech API (SAPI). No API keys, no internet required.

---

## Requirements

| Tool | Download |
|------|----------|
| .NET 6 SDK or later | https://dotnet.microsoft.com/download |
| Windows 10 / 11 | (SAPI is built-in) |

> **Note:** This app uses `System.Speech` which only works on Windows.

---

## Build & Run

### Option A – Run directly with `dotnet run`
```
cd TextToSpeechApp
dotnet run
```

### Option B – Build a standalone EXE
```
cd TextToSpeechApp
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
The EXE will be in `bin\Release\net6.0-windows\win-x64\publish\TextToSpeech.exe`

### Option C – Speak text directly from command line
```
TextToSpeech.exe "Hello, this text will be spoken aloud."
```

---

## Features

| Feature | Description |
|---------|-------------|
| **Speak text** | Type or paste any text to hear it spoken |
| **Multi-line input** | Type long text ending with `##` on its own line |
| **Save to WAV** | Export speech as a `.wav` audio file |
| **Read from file** | Point it at a `.txt` file and it reads the whole thing |
| **Change voice** | Switch between installed Windows voices |
| **Speed control** | Adjust rate from -10 (slow) to +10 (fast) |
| **Volume control** | Set volume from 0 to 100 |
| **CLI mode** | Pass text as argument for quick one-shot use |

---

## Adding More Voices

Windows ships with a small set of voices. To get more (including neural voices):

1. **Windows 11:** Go to  
   `Settings → Time & Language → Speech → Add voices`  
   Neural voices (like "Aria", "Guy", "Jenny") are available there.

2. **Windows 10:** Go to  
   `Settings → Time & Language → Speech → Add voices`  
   Older voices only; for neural voices consider upgrading or using WSL.

---

## Troubleshooting

| Issue | Fix |
|-------|-----|
| "System.Speech not found" | Run `dotnet add package System.Speech` |
| No voices listed | Install voices via Windows Settings (see above) |
| Build fails on Linux/macOS | This app requires Windows; SAPI is Windows-only |
| Audio device error | Check your default playback device in Windows Sound settings |

---

## Project Structure

```
TextToSpeechApp/
├── Program.cs            ← Main application code
├── TextToSpeech.csproj   ← Project file
└── README.md             ← This file
```