# OMNIA - Required Extensions & Tools

## Essential Visual Studio Extensions for WPF Development

### 1. XAML Tools & Designers

#### **XAML Styler** (Highly Recommended)
- **What it does**: Auto-formats XAML code with consistent styling
- **Install**: Extensions → Manage Extensions → Search "XAML Styler"
- **Why you need it**: Keeps your XAML clean and readable
- **Link**: https://marketplace.visualstudio.com/items?itemName=TeamXavalon.XAMLStyler

#### **WPF XAML Designer** (Built-in)
- **What it does**: Visual designer for XAML
- **Install**: Should be included with Visual Studio 2022
- **Verify**: Tools → Get Tools and Features → .NET desktop development

#### **XAML IntelliSense**
- **What it does**: Code completion for XAML
- **Install**: Built-in with Visual Studio 2022
- **Enable**: Tools → Options → Text Editor → XAML

---

### 2. Productivity Tools

#### **Productivity Power Tools** (Essential)
- **What it does**: Collection of extensions for VS productivity
- **Install**: Extensions → Manage Extensions → Search "Productivity Power Tools"
- **Features**:
  - Solution Error Visualizer
  - Quick Launch Tasks
  - Time Stamp Margin
- **Link**: https://marketplace.visualstudio.com/items?itemName=VisualStudioPlatformTeam.ProductivityPowerPack2022

#### **ReSharper** (Optional - Paid)
- **What it does**: Advanced code analysis and refactoring
- **Install**: https://www.jetbrains.com/resharper/
- **Alternative**: Use built-in VS IntelliCode (free)
- **Why**: Amazing for C# development, but expensive

---

### 3. Git & Version Control

#### **GitHub Extension for Visual Studio**
- **What it does**: GitHub integration
- **Install**: Built-in or Extensions → Search "GitHub"
- **Link**: https://marketplace.visualstudio.com/items?itemName=GitHub.GitHubExtensionforVisualStudio

#### **Git Graph** (Optional)
- **What it does**: Visualize git branches
- **Install**: Extensions → Search "Git Graph"

---

### 4. Code Quality & Analysis

#### **SonarLint** (Recommended)
- **What it does**: Real-time code quality analysis
- **Install**: Extensions → Search "SonarLint"
- **Link**: https://marketplace.visualstudio.com/items?itemName=SonarSource.SonarLintforVisualStudio2022

#### **Code Maid** (Very Useful)
- **What it does**: Code cleanup and organization
- **Install**: Extensions → Search "Code Maid"
- **Features**:
  - Remove unused using statements
  - Sort and organize code
  - XAML cleanup
- **Link**: https://marketplace.visualstudio.com/items?itemName=SteveCadwallader.CodeMaidVS2022

---

### 5. NuGet Package Management

#### **NuGet Package Manager** (Built-in)
- **What it does**: Manage project dependencies
- **Access**: Tools → NuGet Package Manager → Manage NuGet Packages
- **Required Packages for OMNIA**:
  - LibreHardwareMonitorLib (v0.9.3)
  - Microsoft.Data.Sqlite (v8.0.0)
  - Newtonsoft.Json (v13.0.3)

---

### 6. Debugging & Performance

#### **XAML Binding Failures** (Built-in Feature)
- **Enable**: Debug → Windows → Output
- **Shows**: XAML binding errors during runtime

#### **Performance Profiler** (Built-in)
- **Access**: Debug → Performance Profiler
- **Use for**: Analyzing app performance

#### **Snoop** (WPF Inspector - External Tool)
- **What it does**: Inspect WPF visual tree at runtime
- **Install**: Download from https://github.com/snoopwpf/snoop
- **Why**: Essential for debugging WPF UI issues

---

### 7. UI/UX Design

#### **Color Picker Extension**
- **What it does**: Pick colors from screen
- **Install**: Extensions → Search "Color Picker"
- **Link**: https://marketplace.visualstudio.com/items?itemName=ShemeerNS.ColorPickerforVisualStudio

#### **Image Optimizer** (Optional)
- **What it does**: Optimize images for app
- **Install**: Extensions → Search "Image Optimizer"

---

### 8. Testing

#### **Test Explorer** (Built-in)
- **Access**: View → Test Explorer
- **Use for**: Running unit tests

#### **NUnit or xUnit** (Testing Frameworks)
- **Install via NuGet**:
  - NUnit (v3.14.0)
  - xUnit (v2.6.0)

---

## Installation Guide

### Method 1: Visual Studio Extensions Manager

1. Open Visual Studio 2022
2. Click **Extensions → Manage Extensions**
3. Search for each extension by name
4. Click **Download**
5. Close Visual Studio to complete installation
6. Reopen Visual Studio

### Method 2: Visual Studio Marketplace

1. Visit https://marketplace.visualstudio.com/
2. Search for extension
3. Click "Download"
4. Run the downloaded .vsix file
5. Follow installation wizard

---

## Must-Have Extensions Priority List

### Top Priority (Install First)
1. ✅ XAML Styler
2. ✅ Code Maid
3. ✅ Productivity Power Tools
4. ✅ SonarLint

### High Priority
5. ✅ GitHub Extension
6. ✅ Color Picker
7. ✅ Snoop (external tool)

### Nice to Have
8. ReSharper (paid alternative)
9. Git Graph
10. Image Optimizer

---

## External Tools

### 1. **Snoop** (WPF Inspector)
```
Download: https://github.com/snoopwpf/snoop/releases
Install: Extract and run Snoop.exe
Use: Attach to running OMNIA process to inspect UI
```

### 2. **Blend for Visual Studio** (Optional)
```
What: Advanced XAML designer
Install: Visual Studio Installer → Modify → Individual Components → Blend for Visual Studio
Use: Creating complex animations and visual states
```

### 3. **.NET SDK 8.0**
```
Download: https://dotnet.microsoft.com/download/dotnet/8.0
Verify: Open terminal and run: dotnet --version
Should show: 8.0.x
```

---

## NuGet Packages Already Configured

Your `OMNIA.csproj` already includes:

```xml
<PackageReference Include="LibreHardwareMonitorLib" Version="0.9.3" />
<PackageReference Include="Microsoft.Data.Sqlite" Version="8.0.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

### Additional Packages You May Need Later

```bash
# For MVVM framework
Install-Package CommunityToolkit.Mvvm

# For modern UI controls
Install-Package ModernWpfUI

# For icons (instead of emojis)
Install-Package FontAwesome.WPF

# For charts/graphs
Install-Package LiveCharts.Wpf

# For HTTP requests
Install-Package System.Net.Http.Json
```

---

## Visual Studio Settings to Enable

### 1. XAML IntelliSense
- Tools → Options → Text Editor → XAML
- ✅ Enable IntelliSense
- ✅ Enable statement completion

### 2. Line Numbers
- Tools → Options → Text Editor → All Languages
- ✅ Line numbers

### 3. XAML Formatting
- Tools → Options → Text Editor → XAML → Formatting
- ✅ Format document on save

### 4. Dark Theme (Optional)
- Tools → Options → Environment → General
- Color theme: **Dark**

### 5. Auto Save
- Tools → Options → Environment → Documents
- ✅ Save documents as UTF-8 without signature

---

## Quick Install Commands (Package Manager Console)

Open: **Tools → NuGet Package Manager → Package Manager Console**

```powershell
# MVVM Toolkit
Install-Package CommunityToolkit.Mvvm

# Modern UI Controls
Install-Package ModernWpfUI

# Font Awesome Icons
Install-Package FontAwesome.WPF

# LiveCharts for graphs
Install-Package LiveCharts.Wpf

# HTTP Client
Install-Package System.Net.Http.Json
```

---

## Verification Checklist

After installing extensions, verify:

- [ ] .NET 8 SDK installed (`dotnet --version`)
- [ ] XAML Styler extension installed
- [ ] Code Maid extension installed
- [ ] NuGet packages restored
- [ ] Solution builds successfully (`Ctrl + Shift + B`)
- [ ] App runs without errors (`F5`)

---

## Keyboard Shortcuts You'll Use

### Essential Shortcuts
- `F5` - Run with debugging
- `Ctrl + F5` - Run without debugging
- `Ctrl + Shift + B` - Build solution
- `Ctrl + K, D` - Format document
- `Ctrl + .` - Quick actions (fix errors)
- `F12` - Go to definition
- `Ctrl + -` - Navigate backward
- `Shift + F12` - Find all references

### XAML Specific
- `Ctrl + K, X` - Insert snippet
- `F7` - Switch to code-behind
- `Shift + F7` - Switch to XAML

---

## Recommended VS Settings for WPF

```
Tools → Options → Text Editor → XAML → Formatting:
✅ Automatically format on paste
✅ Automatically format on document save
✅ Position attributes on separate lines when long

Tools → Options → Debugging:
✅ Enable Just My Code
✅ Enable .NET Framework source stepping
```

---

## Next Steps

1. **Install Priority Extensions** (XAML Styler, Code Maid)
2. **Restore NuGet Packages** in Solution Explorer
3. **Build Solution** (`Ctrl + Shift + B`)
4. **Run OMNIA** (`F5`)
5. **Inspect with Snoop** (download separately)

---

## Troubleshooting

### "Extension won't install"
- Close all Visual Studio instances
- Delete: `%LocalAppData%\Microsoft\VisualStudio\17.0\ComponentModelCache`
- Reopen Visual Studio

### "NuGet restore failed"
- Tools → NuGet Package Manager → Package Manager Settings
- Clear all caches
- Restart Visual Studio

### "XAML designer not working"
- Tools → Options → XAML Designer
- Click "Reset"
- Restart Visual Studio

---

**Ready to develop OMNIA with the best tools!** 🚀
