# ChairCounter — Chair Detection System

A Windows desktop application for automatically detecting and counting chairs in images using a custom-trained **RF-DETR** computer vision model. Built with C# (.NET 10 Windows Forms) and a Python inference backend.

---

## Features

- **Modern Desktop UI** — Clean Windows Forms interface styled with Guna.UI2, featuring a Dashboard view and a dedicated Count Chairs workspace.
- **Image Upload & Preview** — Supports `.jpg`, `.jpeg`, `.png`, and `.bmp` image files.
- **RF-DETR Object Detection** — Runs a custom-trained `RFDETRSmall` model (`chair_model.pt`) via Python to detect and count chairs with configurable confidence thresholding.
- **Interactive Loading Feedback** — Displays an animated loading card with live status updates while inference runs, followed by the final detected chair count.
- **Standalone Test Script** — Includes a CLI test script (`test_rfdetr.py`) to verify model inference and inspect per-chair confidence scores.

---

## Project Structure

```text
ChairCounter/
├── ChairCounter.slnx                     # Visual Studio solution file
└── ChairCounter/
    ├── ChairCounter.csproj               # .NET 10 WinForms project file
    ├── Program.cs                        # Application entry point
    ├── MainForm.cs                       # Main window hosting switchable views
    ├── GenerateApplicationIcon.ps1       # Pre-build script to generate .ico from .png
    ├── Forms/
    │   ├── DashboardControl.cs           # Home / dashboard view
    │   ├── CountChairsControl.cs         # Image selection & chair detection view
    │   └── LoadingControl.cs             # Loading overlay & result display card
    ├── Python/
    │   ├── detect_chairs.py              # Inference script called by the C# app
    │   └── test_rfdetr.py                # Standalone script for testing RF-DETR
    ├── Models/
    │   ├── chair_model.pt                # Custom-trained RF-DETR weights
    │   ├── test_chairs.jpg               # Sample image for testing
    │   ├── yolo11n.onnx                  # Bundled YOLO11n ONNX model
    │   └── yolo11s.onnx                  # Bundled YOLO11s ONNX model
    └── Resources/                        # UI graphics and application icons
```

---

## Tech Stack

- **Desktop App:** C#, .NET 10 (`net10.0-windows`), Windows Forms
- **UI Library:** `Guna.UI2.WinForms` (v2.0.4.8)
- **Inference Backend:** Python, `rfdetr` (`RFDETRSmall`)
- **Additional Packages:** `YoloSharp` (v6.1.1)

---

## Prerequisites

- **Windows** (x64)
- **[.NET 10 SDK](https://dotnet.microsoft.com/)** (or Visual Studio 2022/2026 with the *.NET desktop development* workload)
- **Python 3.10+** with a virtual environment containing `rfdetr` and its dependencies (e.g., PyTorch)

---

## Setup & Installation

### 1. Clone or open the repository

```powershell
git clone <your-repo-url>
cd ChairCounter
```

### 2. Set up the Python environment

Create and activate a virtual environment, then install `rfdetr`:

```powershell
python -m venv chair-env
.\chair-env\Scripts\Activate.ps1
pip install rfdetr
```

### 3. Configure local paths

Before running on a new machine, update the hardcoded Python executable and script paths in `ChairCounter/Forms/CountChairsControl.cs`:

```csharp
string pythonExe = @"<path-to-your-venv>\Scripts\python.exe";
string scriptPath = @"<path-to-repo>\ChairCounter\Python\detect_chairs.py";
```

*(Optional)* If you plan to run `ChairCounter/Python/test_rfdetr.py`, update `MODEL_PATH` and `IMAGE_PATH` inside that file as well.

### 4. Build and run the application

Open `ChairCounter.slnx` in Visual Studio and press **F5**, or run from the command line:

```powershell
dotnet run --project ChairCounter/ChairCounter.csproj
```

> **Note:** Building the project automatically executes `GenerateApplicationIcon.ps1` via PowerShell (`PrepareForBuild`) to generate `Resources/Group 146.ico` from `Resources/Group 146.png`.

---

## Usage

1. Launch **ChairCounter**.
2. From the **Dashboard**, click the button to navigate to the **Count Chairs** screen.
3. Click **Choose Image** and select an image (`.jpg`, `.jpeg`, `.png`, or `.bmp`).
4. Click **Detect Chairs** to run the RF-DETR model.
5. Wait for detection to complete—the total number of detected chairs will appear on the result card and counter display.

### Testing the Python Model Directly

To test the model independently from the UI:

```powershell
.\chair-env\Scripts\python.exe ChairCounter\Python\detect_chairs.py ChairCounter\Models\test_chairs.jpg
```

Expected output:

```text
CHAIR_COUNT=<number>
```

Or run the verbose test script to view individual confidence scores:

```powershell
.\chair-env\Scripts\python.exe ChairCounter\Python\test_rfdetr.py
```

---

## Configuration

- **Confidence Threshold:** Configured in `ChairCounter/Python/detect_chairs.py` (`CONFIDENCE_THRESHOLD = 0.62`). Increase this value to reduce false positives, or decrease it to detect partially occluded chairs.
- **Model Weights:** `detect_chairs.py` loads `ChairCounter/Models/chair_model.pt` automatically relative to the script's directory.
