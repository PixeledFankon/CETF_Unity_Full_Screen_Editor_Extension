<h1 align="center">CETF Pocket Full Screen Editor</h1>

<p align="center">
  <img src="https://img.shields.io/badge/Version-0.2.0.a-8957E5" alt="Version 0.2.0.a">
  <img src="https://img.shields.io/badge/Status-Alpha-D97706" alt="Alpha">
  <img src="https://img.shields.io/badge/Unity-6.4-222222?logo=unity" alt="Developed with Unity 6.4">
  <img src="https://img.shields.io/badge/Language-C%23-68217A" alt="C#">
  <a href="./LICENSE"><img src="https://img.shields.io/badge/License-MIT-238636" alt="MIT License"></a>
</p>

<p align="center">
  Preview your game without the Game View toolbar or edit your scene in fullscreen.<br>
  Press <kbd>F11</kbd> for Game View or <kbd>F12</kbd> for Scene View. Press either key again to return to your layout.<br>
  Play Mode keeps running.
</p>

<p align="center">
  <a href="https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension/releases/download/v0.1.1/CETF_PocketFullScreenEditor.cs">
    <img src="https://img.shields.io/badge/Download_Stable-v0.1.1-2EA44F?style=for-the-badge&amp;logo=github&amp;logoColor=white" alt="Download stable v0.1.1 for Windows">
  </a>
  <a href="./CETF_PocketFullScreenEditor.cs">
    <img src="https://img.shields.io/badge/View_Alpha-v0.2.0.a-8957E5?style=for-the-badge&amp;logo=github&amp;logoColor=white" alt="View the v0.2.0.a alpha script">
  </a>
  <a href="https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension/releases">
    <img src="https://img.shields.io/badge/All_Releases-343A40?style=for-the-badge&amp;logo=github&amp;logoColor=white" alt="All releases">
  </a>
</p>

<p align="center">
  <a href="#installation">Installation</a> •
  <a href="#shortcuts">Shortcuts</a> •
  <a href="#play-mode">Play Mode</a> •
  <a href="#customization">Customization</a> •
  <a href="#emergency-recovery">Recovery</a> •
  <a href="#troubleshooting">Troubleshooting</a> •
  <a href="#license">License</a>
</p>

---

> [!IMPORTANT]
> This guide covers **v0.2.0.a (Alpha)**. Windows is the primary platform. Support for **macOS and Linux is experimental** and needs testing in the Unity Editor.
> The stable **v0.1.1** release is for Windows only.

## Features in v0.2.0.a

- Use fullscreen Game View and Scene View in Edit Mode and Play Mode with customizable shortcuts.
- Open Game View automatically when you press **Play** and choose what happens when you press **Stop**.
- Reopen a fullscreen view after Unity reloads scripts.
- Turn covered-view optimization and debug logging on or off in **Preferences**.
- Open, close and recover fullscreen views from **Tools → CETF**. Use **Log Diagnostics** to check the current state.
- Try fullscreen Game View and Scene View on macOS and Linux.

## Compatibility

CETF is a single C# script for the Unity Editor. It requires no extra packages, scene setup or game build.

| Platform | Status in v0.2.0.a | How CETF chooses a display |
| :--- | :--- | :--- |
| Windows | Primary development platform | Uses the monitor under the mouse cursor. |
| macOS | Experimental | Uses the display containing the center of the focused editor window. |
| Linux | Experimental | Uses the display containing the center of the focused editor window. |

Developed on Windows 11 with Unity 6.4 (`6000.4.9f1`). Windows 10 and other Unity versions need further testing.

## Installation

> [!WARNING]
> **Keep only one copy of CETF in your Unity project.** When updating, close fullscreen and replace the contents of the existing script.
> A second copy can cause compilation errors or duplicate entries under **Tools → CETF**.

1. Open [CETF_PocketFullScreenEditor.cs](./CETF_PocketFullScreenEditor.cs) and click **Download raw file** for the alpha. For the stable Windows version, use the green **Download Stable** button above.
2. Save the script as `Assets/Editor/CETF_PocketFullScreenEditor.cs`. Create the `Editor` folder if needed.
3. Wait for Unity to compile. Open **Tools → CETF → Preferences** to verify the installation.
4. Focus the Unity Editor and press <kbd>F11</kbd> to open Game View. Press it again to return to your layout.

CETF starts automatically in the editor and stays out of game builds. Do not attach it to a GameObject.

To check for updates from Unity, choose **Tools → CETF → GitHub Repository**.

## Shortcuts

| Default shortcut | In the regular editor layout | In either fullscreen view |
| :--- | :--- | :--- |
| <kbd>F11</kbd> | Open Game View without its toolbar | Close fullscreen |
| <kbd>F12</kbd> | Open Scene View | Close fullscreen |
| <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F12</kbd> | Cancel pending requests and attempt recovery | Attempt recovery |

Both views work in Edit Mode and Play Mode. You can also use **Tools → CETF → Fullscreen Game View**, **Fullscreen Scene View** or **Close Fullscreen**.

> [!TIP]
> To switch from fullscreen Game View to fullscreen Scene View, press <kbd>F12</kbd> twice. The first press closes Game View. The second opens Scene View.

## Play Mode

Open **Tools → CETF → Preferences** and enable **Fullscreen Game View on Play**. This setting is off by default.

When you press **Play**, CETF opens Game View once if Unity has focus and no CETF window is already open. You can close it manually and keep playing.

Use **On Play Mode Exit** to choose what happens when you press **Stop**.

| Setting | Opened automatically on Play | Opened manually |
| :--- | :--- | :--- |
| **Close Automatic Only** (default) | Closes | Stays open |
| **Always Close** | Closes | Closes |
| **Keep Open** | Stays open | Stays open |

For example, if you open Scene View manually while testing your game, **Close Automatic Only** leaves it open when you stop the game.

## Customization

Open **Tools → CETF → Preferences** or find **CETF Pocket Full Screen** in Unity's Preferences window.

### Change your shortcuts

1. Choose a different key combination for each view.
2. Select any modifiers you want and click **Apply**.
3. To restore the defaults, click **Reset to F11 / F12**.

| Key type | Available keys | Rule |
| :--- | :--- | :--- |
| Function keys | F1–F12 | Can be used without modifiers. |
| Letters | A–Z | Require Ctrl or Alt. |
| Numbers | 0–9 | Require Ctrl or Alt. |
| Modifiers | Ctrl, Shift, Alt | Can be combined. |

**Ctrl + Shift + F12** is reserved for recovery. CETF also rejects combinations that use F4 with Ctrl or Alt to avoid closing windows accidentally.

Only shortcut changes require **Apply**. Other preferences save immediately. Settings are shared across projects for the current user.

### Restore fullscreen after a script reload

Enable **Restore Fullscreen After Script Reload** to let CETF try to reopen Game View or Scene View after Unity recompiles scripts. The setting is off by default.

CETF waits up to 30 seconds after the reload for Unity to be ready and focused. It remembers the view type and tries to use the previous display. It does not restore camera position or game state, and it runs only within the current editor session.

### Optimization

**Optimize Covered Views** is experimental and enabled by default. CETF tries to skip unnecessary drawing in docked Game View and Scene View tabs that the fullscreen window completely covers.

If a tab stops updating, close fullscreen and turn off **Optimize Covered Views** in Preferences. In the alpha, you can change this setting without editing the script.

### Diagnostics

Use **Tools → CETF → Log Diagnostics** to print a single status report in the Unity Console. It includes the CETF and Unity versions, platform, active view, Play Mode state and optimization status.

Select **Enable Debug Logging** in Preferences to record window activity and count skipped GUI calls. Logging is off by default. You can request a status report at any time.

## Emergency Recovery

If a fullscreen window gets stuck, focus Unity and press the recovery shortcut.

<p align="center">
  <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F12</kbd>
</p>

You can also use **Tools → CETF → Recover Fullscreen**. On macOS and Linux, try the **Close** button in the upper-right corner of the fullscreen window.

Recovery cancels pending fullscreen requests and attempts to close windows created by CETF while preserving your editor layout. Unity must still be responsive.

## Known limitations

- CETF creates a separate window. Its camera, zoom or other settings may differ from those of the original docked tab.
- Monitors with different display scaling settings may affect window size or placement.
- On macOS and Linux, system panels and window stacking depend on the desktop environment.
- Unity, the operating system, other extensions or your game may also respond to the same shortcuts.
- CETF uses internal Unity Editor APIs that may change between Unity versions.

## Troubleshooting

<details>
<summary><strong>Unity reports duplicate methods, ambiguous members or menu conflicts</strong></summary>

Search the project for `CETF_PocketFullScreenEditor`. Check for a second script such as `CETF_PocketFullScreenEditor1.cs` or an older copy in another folder.

Keep the intended version and remove the duplicate from the project. Wait for Unity to recompile, then clear the Console and check whether the errors return.

</details>

<details>
<summary><strong>The shortcuts do not work</strong></summary>

Focus Unity, click outside any text field and try opening a view from **Tools → CETF**. If the menu works, check for conflicting shortcuts and try another key combination in Preferences.

</details>

<details>
<summary><strong>The CETF menu or the new settings are missing</strong></summary>

Check that the script is in `Assets/Editor/` and resolve any compilation errors in the Console. If you see the menu but cannot find the Play Mode settings, check the version at the top of the script. Those settings require the alpha.

</details>

<details>
<summary><strong>Fullscreen did not return after recompilation</strong></summary>

Check **Restore Fullscreen After Script Reload**. Return focus to Unity, finish editing any text field and let compilation finish. If the restore request has expired, reopen the view with your shortcut.

</details>

<details>
<summary><strong>A window is stuck or a docked view has frozen</strong></summary>

Try [emergency recovery](#emergency-recovery). If a docked view keeps freezing, disable **Optimize Covered Views** in Preferences and test again.

</details>

## Uninstallation

1. Close any active CETF fullscreen window.
2. Delete `CETF_PocketFullScreenEditor.cs` from your project.
3. Wait for Unity to finish recompiling.

## Bug reports

Open an [issue](https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension/issues) or choose **Tools → CETF → Report an Issue**.

The following details help reproduce a problem.

- What you did, what you expected and what happened instead.
- Your CETF version, Unity version and operating system.
- The number of monitors, their resolutions and display scaling.
- The output of **Tools → CETF → Log Diagnostics**, relevant Console errors or screenshots.

## License

Released under the [MIT License](./LICENSE). You can use, modify and distribute CETF in personal and commercial projects. Keep the copyright and permission notices in all copies or substantial portions of the software. The software is provided as is, without warranty.

---

<p align="center">
  Developed by <a href="https://github.com/PixeledFankon"><strong>PixeledFankon</strong></a><br>
  Copyright © 2026 PixeledFankon
</p>
