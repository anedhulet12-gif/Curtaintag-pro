# CurtainTag Pro 🏗️

CurtainTag Pro is a professional Autodesk Revit plugin designed to automate the complex process of annotating curtain wall elevations. It generates clean, non-overlapping dimension rows for Orientation, Condition, and STC ratings in a single click.

![Revit 2024+](https://img.shields.io/badge/Revit-2024%20%7C%202025%20%7C%202026-blue)
![.NET 8](https://img.shields.io/badge/.NET-8.0-green)

## ✨ Features

- **Automatic Dimension Stacking**: Automatically places and stacks three rows of annotations:
  - **Orientation (Z)**: Top row showing the overall wall orientation.
  - **Condition (Y)**: Middle row for general wall conditions.
  - **STC Rating (X)**: Bottom row showing segmented or combined STC ratings.
- **Smart Spacing**: Dynamic, scale-aware spacing ensures dimension rows never overlap, regardless of view scale.
- **Intelligent STC Extraction**: Automatically groups panels by STC rating and generates combined labels (e.g., "STC 42 / STC 45").
- **Professional Deployment**: Supports the Autodesk App Bundle format for seamless installation across Revit 2024, 2025, and 2026.

## 🚀 Installation

### Using the Professional Bundle (Recommended)
1. Download the `CurtainTagPro.bundle` folder.
2. Copy the folder to:
   `%ProgramData%\Autodesk\ApplicationPlugins\`
3. Restart Revit.

### Manual Installation
1. Run `Install_CurtainTagPro.ps1` with PowerShell.
2. The script will automatically detect your Revit versions and install the plugin.

## 🛠️ Requirements

- **Autodesk Revit**: 2024, 2025, or 2026.
- **Runtime**: .NET 8.0 (installed automatically with Revit 2025+).

## 📖 Usage

1. Open a Revit Elevation or Section view.
2. Select one or more Curtain Walls.
3. Click the **"Tag Selected"** button in the **CurtainTag Pro** ribbon tab.
4. The plugin will instantly generate and stack the dimension rows above the wall.

## 🏗️ Development

The project is built using C# and the Revit API. It follows modern .NET 8 standards for high performance and compatibility.

### Building from Source
```powershell
# Build the project
dotnet build CurtainTagPro/CurtainTagPro.csproj -c Release

# Create the deployment bundle
./CreateBundle.ps1
```

---
*Developed for professional BIM workflows.*
