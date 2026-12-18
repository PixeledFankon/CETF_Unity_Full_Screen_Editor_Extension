<h1 align="center">CETF Pocket Full Screen Editor</h1>

<p align="center">
  <img src="https://img.shields.io/badge/Version-0.1.1-8957E5" alt="Version">
  <img src="https://img.shields.io/badge/Platform-Windows-0078D4" alt="Platform">
  <img src="https://img.shields.io/badge/Unity-6.4-222222?logo=unity" alt="Unity">
  <img src="https://img.shields.io/badge/Language-C%23-68217A" alt="Language">
  <a href="./LICENSE">
    <img src="https://img.shields.io/badge/License-MIT-238636" alt="License">
  </a>
</p>

<p align="center">
  A lightweight Unity Editor extension that allows you to open Game View
  and Scene View in fullscreen mode without building your project
  or interrupting Play Mode.
</p>

<p align="center">
  <a href="https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension/releases/download/v0.1.1/CETF_PocketFullScreenEditor.cs">
    <img src="https://img.shields.io/badge/Download-v0.1.1-2EA44F?style=for-the-badge&logo=github&logoColor=white" alt="Download CETF">
  </a>
  <a href="https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension/releases">
    <img src="https://img.shields.io/badge/All_Releases-8957E5?style=for-the-badge&logo=github&logoColor=white" alt="All Releases">
  </a>
</p>

<p align="center">
  <a href="#installation">Installation</a> •
  <a href="#shortcuts">Shortcuts</a> •
  <a href="#customization">Customization</a> •
  <a href="#emergency-recovery">Recovery</a> •
  <a href="#license">License</a>
</p>

---

> [!WARNING]
> **Windows only!**
>
> This extension uses Windows-specific APIs and is currently
> incompatible with macOS and Linux.

> [!IMPORTANT]
> This project is in an early stage of development.
> Compatibility with different Unity versions, Windows versions
> and multi-monitor configurations may vary.

## Features

- Fullscreen Game View without the toolbar.
- Fullscreen Scene View.
- Customizable keyboard shortcuts.
- Multi-monitor support based on cursor position.
- Emergency fullscreen recovery.
- Experimental optimization for covered editor windows.
- Works in both Edit Mode and Play Mode.
- No additional packages required.
- No scene setup required.
- Single-file installation.
- Editor-only functionality.

## Requirements

| Requirement | Details |
| :--- | :--- |
| Operating system | Windows |
| Development environment | Windows 11 |
| Unity version used for development | Unity 6.4 (6000.4.9f1) |
| Language | C# |
| Additional dependencies | None |

Compatibility with Windows 10 and other Unity versions has not
yet been fully tested.

## Installation

### Step 1 - Download

Download [CETF_PocketFullScreenEditor.cs](./CETF_PocketFullScreenEditor.cs)
using the **Download raw file** button.

### Step 2 - Add to your project

Open your Unity project and create an `Editor` folder inside
the `Assets` directory if it does not already exist.

Place the downloaded script in the following location:

    Assets/
    └── Editor/
        └── CETF_PocketFullScreenEditor.cs

### Step 3 - Compile

Wait for Unity to finish compiling the script.

Once compilation is complete, navigate to
**Tools → CETF → Preferences** to verify the installation.

### Step 4 - Enjoy!

Press <kbd>F11</kbd> or <kbd>F12</kbd> to open a fullscreen window.

> [!NOTE]
> Do not attach this script to any GameObject.
> The extension initializes automatically inside the Unity Editor
> and is not included in game builds.

## Shortcuts

### Default keyboard shortcuts

| Shortcut | Action |
| :--- | :--- |
| <kbd>F11</kbd> | Toggle fullscreen Game View |
| <kbd>F12</kbd> | Toggle fullscreen Scene View |
| <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F12</kbd> | Emergency recovery |

### How it works

- Press **F11** to open Game View in fullscreen mode.
- Press **F12** to open Scene View in fullscreen mode.
- Press either shortcut while a fullscreen window is open
  to return to the regular Unity Editor layout.
- Opening or closing a fullscreen window does not stop Play Mode.
- The fullscreen window opens on the monitor where your
  mouse cursor is currently located.

> [!TIP]
> To switch from fullscreen Game View to fullscreen Scene View,
> press F12 twice. The first press closes the current fullscreen
> window and the second opens Scene View.

## Customization

You can customize keyboard shortcuts without modifying
the source code.

Open the preferences through either of the following menu paths:

- **Tools → CETF → Preferences**
- **Edit → Preferences → CETF Pocket Full Screen**

### Changing shortcuts

1. Select a shortcut for Game View.
2. Select a shortcut for Scene View.
3. Select the desired keyboard modifiers.
4. Click **Apply**.

Click **Reset to F11 / F12** to restore the default shortcuts.

### Supported keys

| Type | Available keys |
| :--- | :--- |
| Function keys | F1 - F12 |
| Letters | A - Z |
| Numbers | 0 - 9 |
| Modifiers | Ctrl, Shift, Alt |

### Shortcut restrictions

- Game View and Scene View must use different shortcuts.
- Letters and numbers require Ctrl or Alt.
- Ctrl + Shift + F12 is reserved for emergency recovery.
- Ctrl + F4 and Alt + F4 are restricted to prevent accidental
  window closing.

> [!NOTE]
> Shortcut preferences are saved for the current user and shared
> across Unity projects that use this extension.

> [!WARNING]
> Custom shortcuts may conflict with existing Unity shortcuts,
> Windows shortcuts, other editor extensions or your game controls.

## Emergency Recovery

If a fullscreen window does not close normally, use the following
keyboard shortcut:

<p align="center">
  <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F12</kbd>
</p>

Alternatively, navigate to:

**Tools → CETF → Recover Fullscreen**

The recovery system attempts to close fullscreen windows created
by this extension while preserving your existing editor layout.

> [!IMPORTANT]
> Emergency recovery requires the Unity Editor to remain responsive.

## Optimization

CETF includes an experimental optimization that attempts to reduce
unnecessary GUI repaint operations for covered Game View and
Scene View windows.

This feature is enabled by default.

If you experience rendering issues, you can disable it by changing
the following setting inside the script:

    private static readonly bool OptimizeCoveredViews = false;

Wait for Unity to finish recompiling after making changes.

> [!NOTE]
> Performance improvements may vary depending on your hardware,
> Unity version, editor layout and project complexity.

## Known Limitations

- Currently supports Windows only.
- Uses internal Unity Editor APIs that may change in future versions.
- Fullscreen windows are created separately from existing editor tabs.
- Some view settings may differ from the original docked windows.
- Compatibility with different DPI configurations requires further testing.
- Keyboard shortcuts may conflict with other applications.

## Uninstallation

1. Close any active fullscreen window.
2. Delete `CETF_PocketFullScreenEditor.cs` from your project.
3. Wait for Unity to finish compiling.

## Troubleshooting

<details>
<summary><strong>The shortcuts are not working</strong></summary>

- Make sure the Unity Editor is focused.
- Check your shortcut configuration.
- Check the Unity Console for compilation errors.
- Make sure the script is located inside an Editor folder.
- Check for conflicting keyboard shortcuts.

</details>

<details>
<summary><strong>The fullscreen window will not close</strong></summary>

Press **Ctrl + Shift + F12** to trigger emergency recovery.

Alternatively, use **Tools → CETF → Recover Fullscreen**.

</details>

<details>
<summary><strong>The preferences menu is missing</strong></summary>

Make sure you are running Unity on Windows and that the script
has compiled successfully.

Verify that the script is located inside `Assets/Editor/`.

</details>

<details>
<summary><strong>Rendering issues or frozen editor views</strong></summary>

Close the fullscreen window and disable the experimental
optimization by setting `OptimizeCoveredViews` to `false`.

</details>

## Bug Reports

Found a bug or have a suggestion?

Feel free to open an [Issue](https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension/issues).

When reporting a bug, please include:

- Unity version.
- Windows version.
- CETF version.
- Monitor resolution and display scaling.
- Number of connected monitors.
- Steps to reproduce the issue.
- Console errors or screenshots, if available.

## License

This project is distributed under the [MIT License](./LICENSE).

You are free to use, modify and distribute this extension
in both personal and commercial projects, provided that
the original copyright and permission notices are preserved
in copies or substantial portions of the software.

The software is provided as is, without warranty of any kind.

---

<p align="center">
  Developed by <a href="https://github.com/PixeledFankon"><strong>PixeledFankon</strong></a>
</p>

<p align="center">
  Copyright © 2026 PixeledFankon
</p>
