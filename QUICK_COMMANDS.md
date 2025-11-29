# OMNIA - Quick Command Reference

## After Installing .NET 8 SDK

### Build and Run (First Time)
```bash
cd C:\Users\thebr\OneDrive\Desktop\OMNIA
dotnet restore
dotnet build
dotnet run --project OMNIA\OMNIA.csproj
```

### Quick Run (After First Build)
```bash
dotnet run --project OMNIA\OMNIA.csproj
```

### Just Build (No Run)
```bash
dotnet build
```

### Clean Build
```bash
dotnet clean
dotnet build
```

---

## VS Code Shortcuts

| Action | Shortcut |
|--------|----------|
| Open Terminal | `Ctrl + `` |
| Run Task | `Ctrl + Shift + B` |
| Command Palette | `Ctrl + Shift + P` |
| Open File | `Ctrl + P` |
| Save All | `Ctrl + K, S` |

---

## Verify .NET SDK Installation
```bash
dotnet --version
dotnet --list-sdks
dotnet --info
```

---

## Download Link
**.NET 8 SDK for Windows x64**
https://dotnet.microsoft.com/download/dotnet/8.0

Direct link:
https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-8.0.404-windows-x64-installer
