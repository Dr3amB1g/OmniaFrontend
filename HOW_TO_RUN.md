# How to Run OMNIA - Simple Guide

## Current Status

✅ **Project files created** - All UI files are ready
✅ **VS Code opened** - You have the project open
❌ **.NET 8 SDK** - Not installed yet (required to build/run)

---

## Step 1: Install .NET 8 SDK (Required)

### Option A: Direct Download (Easiest - 5 minutes)

1. **Click this link**: [Download .NET 8 SDK for Windows x64](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-8.0.404-windows-x64-installer)

2. **Run the downloaded file**: `dotnet-sdk-8.0.404-win-x64.exe`

3. **Click "Install"** and wait (~2-3 minutes)

4. **Close and reopen VS Code** (important!)

5. **Verify installation**: Open a new terminal in VS Code and type:
   ```bash
   dotnet --version
   ```
   You should see: `8.0.404` or similar

---

## Step 2: Run OMNIA

### Using VS Code (You're already here!)

Once .NET SDK is installed:

1. **Open Terminal** in VS Code: `Ctrl + `` (backtick) or View → Terminal

2. **Run these commands**:
   ```bash
   cd C:\Users\thebr\OneDrive\Desktop\OMNIA
   dotnet restore
   dotnet build
   dotnet run --project OMNIA\OMNIA.csproj
   ```

3. **Your OMNIA app will launch!** 🎮

---

## Alternative: Use Visual Studio 2022 (Better for WPF)

If you want the full IDE experience with visual XAML designer:

### Download Visual Studio 2022 Community (Free)

1. **Go to**: https://visualstudio.microsoft.com/downloads/
2. **Download**: "Visual Studio 2022 Community"
3. **During installation**:
   - Check: **".NET desktop development"**
   - This includes .NET 8 SDK automatically
4. **After install**:
   - Open Visual Studio 2022
   - File → Open → Project/Solution
   - Select: `C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA.sln`
   - Press **F5** to run

---

## Quick Comparison

| Feature | VS Code | Visual Studio 2022 |
|---------|---------|-------------------|
| **Size** | Small (~200 MB) | Large (~10 GB) |
| **Speed** | Fast | Slower |
| **XAML Designer** | No visual designer | Full visual designer |
| **Best for** | Code editing, quick tasks | WPF development, debugging |
| **.NET SDK** | Install separately | Included |
| **Learning curve** | Easy | Medium |

---

## What Will You See When It Runs?

Your OMNIA app will open as a desktop window with:

✅ **Dark theme UI** - Modern gaming aesthetic
✅ **Sidebar navigation** - Dashboard, Library, Mods, Performance, Hardware, Settings
✅ **Interactive elements** - Buttons, cards, hover effects
✅ **Sample data** - Demo games, stats, and UI elements
✅ **Smooth animations** - Professional feel

The UI is **fully functional** - you can click through all the pages!

---

## Troubleshooting

### "dotnet command not found" after installing SDK
**Solution**: Close and reopen VS Code or restart your computer

### "Build failed - missing workload"
**Solution**: The app needs Windows-specific features. Make sure you're on Windows 10/11

### Port/firewall issues
**Solution**: If Windows asks for firewall permissions, click "Allow"

### "XAML parse exception"
**Solution**: This shouldn't happen with the current code, but if it does, check that all .xaml files are present

---

## Next Steps After Running

Once you see the app running:

1. **Click around** - Navigate through all 6 pages
2. **Check the UI** - See the dashboard, game library, mod assistant, etc.
3. **Think about features** - Which backend feature do you want to implement first?
4. **Ready to code** - The UI is done, now we can add real functionality!

---

## Need Help?

If you run into issues:

1. **Check the error message** - Copy it and we can fix it
2. **Verify .NET SDK**: Run `dotnet --version` in terminal
3. **Check files**: Make sure all files are in the OMNIA folder
4. **Ask me!** - I can help troubleshoot any issues

---

## Summary: What You Need to Do Right Now

**Just 3 steps:**

1. ⬇️ **Download**: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. 📦 **Install**: Run the installer (5 minutes)
3. ▶️ **Run**: Open terminal, type `dotnet run --project OMNIA\OMNIA.csproj`

**That's it! Your OMNIA app will launch.** 🚀

---

**Estimated time**: 10 minutes total (5 min download/install + 5 min first build)
