#region CETF - Documentation

// ============================================================
// CETF Pocket Full Screen Editor
// ============================================================
//
// Author  : PixeledFankon
// Version : 0.1.1
// License : MIT
//
// Copyright (c) 2026 PixeledFankon
//
// GitHub:
// https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension
//
// See "CETF - License" for the full license terms.
//
// ============================================================
// DESCRIPTION
// ============================================================
//
// A lightweight Unity Editor extension that allows you to open
// Game View and Scene View in fullscreen mode without building
// your project or interrupting Play Mode.
//
// ============================================================
// REQUIREMENTS
// ============================================================
//
// - Windows 10 / 11
// - Developed using Unity 6000.4.9f1
// - No additional packages required
//
// ============================================================
// INSTALLATION
// ============================================================
//
// 1. Open your Unity project.
// 2. Create an "Editor" folder inside "Assets" if it does
//    not already exist.
// 3. Place this script inside the "Editor" folder.
// 4. Wait for Unity to finish compiling.
// 5. Enjoy!
//
// Do not attach this script to any GameObject.
//
// ============================================================
// DEFAULT SHORTCUTS
// ============================================================
//
// F11 - Toggle fullscreen Game View.
// F12 - Toggle fullscreen Scene View.
//
// Press either shortcut while in fullscreen mode to return
// to the regular Unity Editor layout.
//
// The fullscreen window opens on the monitor where your
// mouse cursor is currently located.
//
// ============================================================
// CUSTOMIZATION
// ============================================================
//
// To change the default shortcuts, navigate to:
//
// Tools > CETF > Preferences
//
// Or:
//
// Edit > Preferences > CETF Pocket Full Screen
//
// Select your preferred shortcuts and click "Apply".
// Click "Reset to F11 / F12" to restore default shortcuts.
//
// ============================================================
// EMERGENCY RECOVERY
// ============================================================
//
// If the fullscreen window does not close normally, press:
//
// Ctrl + Shift + F12
//
// Alternatively, navigate to:
//
// Tools > CETF > Recover Fullscreen
//
// Recovery attempts to close fullscreen windows created by
// this extension while preserving your existing editor layout.
//
// ============================================================
// OPTIMIZATION
// ============================================================
//
// The extension attempts to reduce unnecessary GUI rendering
// of covered Game View and Scene View windows.
//
// If you experience rendering issues, change the following
// setting inside this script:
//
// OptimizeCoveredViews = false;
//
// ============================================================
// UNINSTALLATION
// ============================================================
//
// 1. Exit fullscreen mode.
// 2. Delete this script from your project.
// 3. Wait for Unity to finish compiling.
//
// ============================================================
// NOTES
// ============================================================
//
// - This extension is intended for the Unity Editor only.
// - It is not included in game builds.
// - Shortcut settings are shared across projects for the
//   current user.
// - Some shortcuts may conflict with other editor extensions.
// - Internal Unity APIs may change in future Unity versions.
//
// ============================================================

#endregion

#region CETF - License

// ============================================================
// LICENSE INFORMATION
// ============================================================
//
// This extension is distributed under the MIT License.
//
// You are free to:
//
// - Use this extension in personal and commercial projects.
// - Modify the source code to suit your needs.
// - Share and redistribute this extension.
// - Include this extension in other tools and software.
// - Sell original or modified copies of this extension.
//
// You must:
//
// - Preserve the original copyright notice.
// - Include the MIT License notice in all copies or
//   substantial portions of this software.
//
// You are not required to:
//
// - Request permission from the original author.
// - Pay royalties or licensing fees.
// - Publish your modifications or project source code.
// - Credit the author in games created using this tool,
//   provided that the extension itself is not distributed
//   as part of the game.
//
// This summary is provided for convenience.
// The full license terms below govern the use of this software.
//
// ============================================================
// MIT LICENSE
// ============================================================
//
// Copyright (c) 2026 PixeledFankon
//
// Permission is hereby granted, free of charge, to any person
// obtaining a copy of this software and associated documentation
// files (the "Software"), to deal in the Software without
// restriction, including without limitation the rights to use,
// copy, modify, merge, publish, distribute, sublicense, and/or
// sell copies of the Software, and to permit persons to whom
// the Software is furnished to do so, subject to the following
// conditions:
//
// The above copyright notice and this permission notice shall
// be included in all copies or substantial portions of the
// Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
// OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
// HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
// WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
// FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE
// OR OTHER DEALINGS IN THE SOFTWARE.
//
// ============================================================

#endregion


#if UNITY_EDITOR_WIN

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEditor;


[InitializeOnLoad]
public static class CETF_PocketFullScreenEditor
{

    #region Settings

    private static readonly bool OptimizeCoveredViews = true;

    private const string PreferencesPath = "Preferences/CETF Pocket Full Screen";

    private const string PrefGame = "CETF.PocketFullScreenEditor.v1.Game";
    private const string PrefScene = "CETF.PocketFullScreenEditor.v1.Scene";
    private const string WindowPrefix = "CETF.PocketFullScreenEditor.Popup.";

    private const int VK_F11 = 0x7A;
    private const int VK_F12 = 0x7B;

    private const int Ctrl = 1 << 8;
    private const int Shift = 1 << 9;
    private const int Alt = 1 << 10;

    private const int Recovery = Ctrl | Shift | VK_F12;

    private static readonly string[] KeyNames = Sand_BuildKeyNames();

    private static int _gameKey;
    private static int _sceneKey;

    private static int _draftGame;
    private static int _draftScene;

    private static bool _gameHeld;
    private static bool _sceneHeld;
    private static bool _recoveryHeld;
    private static bool _rearm = true;

    private const BindingFlags Flags =
        BindingFlags.Instance |
        BindingFlags.Public |
        BindingFlags.NonPublic;

    #endregion


    #region Sand - Window state

    private static readonly uint _processId =
        (uint)System.Diagnostics.Process.GetCurrentProcess().Id;

    private static readonly Type _gameViewType;

    private static EditorWindow _fullscreenWindow;
    private static EditorWindow _previousWindow;

    private static IntPtr _windowHandle;
    private static RECT _monitorBounds;

    private static HashSet<IntPtr> _previousHandles;

    private static string _windowTitle;
    private static double _attachDeadline;

    private static bool _topmost;

    #endregion


    #region Shell - Optimization state

    private static readonly FieldInfo Parent =
        typeof(EditorWindow).GetField("m_Parent", Flags);

    private static readonly FieldInfo Draw =
        Parent?.FieldType.GetField("m_OnGUI", Flags);

    private static readonly PropertyInfo ActiveTab =
        Parent?.FieldType.GetProperty("actualView", Flags);

    private static readonly List<(
        EditorWindow view,
        UnityEngine.Object host,
        Delegate original)> Suspended = new();

    private static Delegate _skipDraw;

    private static bool _suspended;
    private static bool _unsupported;

    #endregion


    #region Initialization

    static CETF_PocketFullScreenEditor()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            _gameViewType = assembly.GetType("UnityEditor.GameView");

            if (_gameViewType != null) break;
        }

        if (Application.isBatchMode) return;

        Sand_LoadBindings();

        EditorApplication.delayCall += Sand_CloseOrphans;
        EditorApplication.update += Sand_Update;

        AssemblyReloadEvents.beforeAssemblyReload += Sand_Close;
        EditorApplication.quitting += Sand_Close;
    }

    #endregion


    #region Sand - Preferences

    [MenuItem("Tools/CETF/Preferences")]
    private static void Sand_ShowPreferences()
    {
        SettingsService.OpenUserPreferences(PreferencesPath);
    }


    [SettingsProvider]
    private static SettingsProvider Sand_SettingsProvider()
    {
        return new SettingsProvider(
            PreferencesPath,
            SettingsScope.User)
        {
            label = "CETF Pocket Full Screen",

            guiHandler = _ => Sand_DrawPreferences(),

            keywords = new HashSet<string>
            {
                "CETF",
                "Fullscreen",
                "Shortcuts",
                "Game",
                "Scene"
            }
        };
    }


    private static string[] Sand_BuildKeyNames()
    {
        var names = new List<string>();

        for (int i = 1; i <= 12; i++)
            names.Add("F" + i);

        for (char c = 'A'; c <= 'Z'; c++)
            names.Add(c.ToString());

        for (char c = '0'; c <= '9'; c++)
            names.Add(c.ToString());

        return names.ToArray();
    }


    private static int Sand_KeyIndex(
        int key)
    {
        if (key >= 0x70 && key <= 0x7B)
            return key - 0x70;

        if (key >= 'A' && key <= 'Z')
            return 12 + key - 'A';

        if (key >= '0' && key <= '9')
            return 38 + key - '0';

        return -1;
    }


    private static int Sand_KeyCode(
        int index)
    {
        if (index < 12)
            return 0x70 + index;

        if (index < 38)
            return 'A' + index - 12;

        return '0' + index - 38;
    }


    private static string Sand_Error(
        int game,
        int scene)
    {
        if (game == scene)
            return "Game View and Scene View need different shortcuts.";

        foreach (int binding in new[] { game, scene })
        {
            int key = binding & 255;

            if ((binding & ~(255 | Ctrl | Shift | Alt)) != 0 ||
                Sand_KeyIndex(key) < 0)
                return "Unsupported shortcut.";

            if (binding == Recovery)
                return "Ctrl + Shift + F12 is reserved for recovery.";

            if (key == 0x73 && (binding & (Ctrl | Alt)) != 0)
                return "Ctrl + F4 and Alt + F4 can close windows. Choose another key.";

            if (key < 0x70 && (binding & (Ctrl | Alt)) == 0)
                return "Letters and numbers require Ctrl or Alt.";
        }

        return null;
    }


    private static void Sand_LoadBindings()
    {
        _gameKey = EditorPrefs.GetInt(PrefGame, VK_F11);
        _sceneKey = EditorPrefs.GetInt(PrefScene, VK_F12);

        if (Sand_Error(_gameKey, _sceneKey) != null)
        {
            _gameKey = VK_F11;
            _sceneKey = VK_F12;
        }

        _draftGame = _gameKey;
        _draftScene = _sceneKey;

        _rearm = true;
    }


    private static int Sand_DrawBinding(
        string label,
        int binding)
    {
        EditorGUILayout.LabelField(
            label,
            EditorStyles.boldLabel);

        using (new EditorGUILayout.HorizontalScope())
        {
            int index = EditorGUILayout.Popup(
                Sand_KeyIndex(binding & 255),
                KeyNames,
                GUILayout.Width(80));

            int value = Sand_KeyCode(index);

            if (GUILayout.Toggle(
                (binding & Ctrl) != 0,
                "Ctrl",
                GUILayout.Width(55)))
                value |= Ctrl;

            if (GUILayout.Toggle(
                (binding & Shift) != 0,
                "Shift",
                GUILayout.Width(55)))
                value |= Shift;

            if (GUILayout.Toggle(
                (binding & Alt) != 0,
                "Alt",
                GUILayout.Width(45)))
                value |= Alt;

            return value;
        }
    }


    private static void Sand_DrawPreferences()
    {
        using (new EditorGUILayout.VerticalScope(
            EditorStyles.inspectorDefaultMargins))
        {
            _draftGame = Sand_DrawBinding(
                "Game View",
                _draftGame);

            EditorGUILayout.Space();

            _draftScene = Sand_DrawBinding(
                "Scene View",
                _draftScene);

            EditorGUILayout.Space();

            string error = Sand_Error(
                _draftGame,
                _draftScene);

            if (error != null)
                EditorGUILayout.HelpBox(
                    error,
                    MessageType.Error);

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(
                    error != null ||
                    (_gameKey == _draftGame &&
                     _sceneKey == _draftScene)))
                {
                    if (GUILayout.Button("Apply"))
                    {
                        EditorPrefs.SetInt(PrefGame, _draftGame);
                        EditorPrefs.SetInt(PrefScene, _draftScene);

                        Sand_LoadBindings();
                    }
                }

                if (GUILayout.Button("Reset to F11 / F12"))
                {
                    EditorPrefs.DeleteKey(PrefGame);
                    EditorPrefs.DeleteKey(PrefScene);

                    Sand_LoadBindings();
                }

                GUILayout.FlexibleSpace();
            }

            EditorGUILayout.HelpBox(
                "Recovery: Ctrl + Shift + F12. " +
                "Settings apply across projects for this user. " +
                "These shortcuts do not block Unity, Windows or game shortcuts.",
                MessageType.Info);
        }
    }

    #endregion


    #region Sand - Recovery

    [MenuItem("Tools/CETF/Recover Fullscreen")]
    private static void Sand_Recover()
    {
        _rearm = true;

        try
        {
            Sand_Close();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }

        Sand_CloseOrphans();
    }


    private static bool Sand_IsMarker(
        string value)
    {
        return value != null &&
            value.StartsWith(
                WindowPrefix,
                StringComparison.Ordinal) &&
            Guid.TryParseExact(
                value.Substring(WindowPrefix.Length),
                "N",
                out _);
    }


    private static object Sand_Container(
        EditorWindow view)
    {
        var host = Parent?.GetValue(view);

        return host?.GetType()
            .GetProperty("window", Flags)?
            .GetValue(host);
    }


    private static void Sand_ExcludeFromLayout(
        EditorWindow view)
    {
        try
        {
            object container = Sand_Container(view);

            if (container == null) return;

            container.GetType()
                .GetField("m_DontSaveToLayout", Flags)?
                .SetValue(container, true);
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                "CETF: could not exclude popup from layout. " +
                e.Message);
        }
    }


    private static void Sand_CloseOrphans()
    {
        if (Application.isBatchMode) return;

        foreach (EditorWindow view in
            Resources.FindObjectsOfTypeAll<EditorWindow>())
        {
            try
            {
                if (view == null ||
                    view == _fullscreenWindow)
                    continue;

                if (view.GetType() != _gameViewType &&
                    view.GetType() != typeof(SceneView))
                    continue;

                if (!Sand_IsMarker(view.name) &&
                    !Sand_IsMarker(view.titleContent?.text))
                    continue;

                if (view.docked) continue;

                object container = Sand_Container(view);

                object popup = container?.GetType()
                    .GetProperty("isPopup", Flags)?
                    .GetValue(container);

                if (popup is bool isPopup && !isPopup)
                    continue;

                view.Close();
            }
            catch (Exception e)
            {
                Debug.LogWarning(
                    "CETF: could not recover a popup. " +
                    e.Message);
            }
        }
    }

    #endregion


    #region Sand - Window controls

    private static int Sand_Modifiers()
    {
        int mods = 0;

        if (Sand_IsKeyDown(0x11)) mods |= Ctrl;
        if (Sand_IsKeyDown(0x10)) mods |= Shift;
        if (Sand_IsKeyDown(0x12)) mods |= Alt;

        if (Sand_IsKeyDown(0x5B) ||
            Sand_IsKeyDown(0x5C))
            mods |= 1 << 11;

        return mods;
    }


    private static void Sand_Update()
    {
        IntPtr foreground = Sand_GetForegroundWindow();

        bool focused = Sand_IsUnityWindow(foreground);

        if (focused)
        {
            int mods = Sand_Modifiers();

            bool rescue =
                Sand_IsKeyDown(VK_F12) &&
                mods == (Ctrl | Shift);

            bool recover = rescue && !_recoveryHeld;

            _recoveryHeld = rescue;

            if (recover)
            {
                Sand_Recover();
                return;
            }

            bool game = Sand_IsKeyDown(_gameKey & 255);
            bool scene = Sand_IsKeyDown(_sceneKey & 255);

            bool openGame =
                game &&
                !_gameHeld &&
                (_gameKey & ~255) == mods;

            bool openScene =
                scene &&
                !_sceneHeld &&
                (_sceneKey & ~255) == mods;

            _gameHeld = game;
            _sceneHeld = scene;

            if (!_rearm &&
                !rescue &&
                (openGame || openScene))
            {
                if (_fullscreenWindow != null)
                {
                    Sand_Close();
                }
                else if (!EditorGUIUtility.editingTextField)
                {
                    Sand_Open(
                        openGame
                        ? _gameViewType
                        : typeof(SceneView));
                }

                return;
            }

            _rearm = false;
        }
        else
        {
            _rearm = true;
            _recoveryHeld = false;
        }

        if (_fullscreenWindow == null)
        {
            if (_suspended ||
                _windowHandle != IntPtr.Zero ||
                _previousHandles != null)
                Sand_Close();

            return;
        }

        if (_windowHandle == IntPtr.Zero)
            Sand_TryAttachNativeWindow();
        else
            Sand_UpdateWindowOrder(foreground);

        Shell_UpdateCoveredViews(foreground);
    }


    public static void Sand_Open(
        Type windowType)
    {
        if (windowType == null ||
            !typeof(EditorWindow).IsAssignableFrom(windowType))
            return;

        Sand_Close();

        if (!Sand_TryGetMonitorBounds(out _monitorBounds))
            return;

        _previousWindow = EditorWindow.focusedWindow;
        _previousHandles = Sand_GetUnityWindowHandles();

        try
        {
            _fullscreenWindow = (EditorWindow)
                ScriptableObject.CreateInstance(windowType);

            _windowTitle = WindowPrefix +
                Guid.NewGuid().ToString("N");

            _fullscreenWindow.name = _windowTitle;

            _fullscreenWindow.titleContent =
                new GUIContent(_windowTitle);

            _fullscreenWindow.minSize = Vector2.one;
            _fullscreenWindow.maxSize = new Vector2(20000, 20000);

            float scale = EditorGUIUtility.pixelsPerPoint;

            _fullscreenWindow.position = new Rect(
                _monitorBounds.Left / scale,
                _monitorBounds.Top / scale,
                _monitorBounds.Width / scale,
                _monitorBounds.Height / scale
            );

            _fullscreenWindow.ShowPopup();

            Sand_ExcludeFromLayout(_fullscreenWindow);

            Sand_HideToolbar(_fullscreenWindow);

            _fullscreenWindow.titleContent =
                new GUIContent(_windowTitle);

            _fullscreenWindow.Focus();

            _attachDeadline =
                EditorApplication.timeSinceStartup + 2.0;

            Sand_TryAttachNativeWindow();
        }
        catch (Exception exception)
        {
            Sand_Close();

            Debug.LogException(exception);
        }
    }


    public static void Sand_Close()
    {
        Shell_RestoreViews();

        if (_windowHandle != IntPtr.Zero &&
            Sand_IsWindow(_windowHandle) &&
            Sand_IsUnityWindow(_windowHandle) &&
            _previousHandles != null &&
            !_previousHandles.Contains(_windowHandle))
        {
            Sand_SetWindowPos(
                _windowHandle,
                HWND_NOTOPMOST,
                0, 0, 0, 0,
                SWP_NOMOVE |
                SWP_NOSIZE |
                SWP_NOACTIVATE
            );
        }

        EditorWindow window = _fullscreenWindow;
        EditorWindow previous = _previousWindow;

        _fullscreenWindow = null;
        _previousWindow = null;

        _windowHandle = IntPtr.Zero;
        _previousHandles = null;
        _windowTitle = null;

        _topmost = false;

        if (window != null) window.Close();

        if (previous != null &&
            Sand_IsUnityWindow(Sand_GetForegroundWindow()))
        {
            previous.Focus();
        }
    }


    private static void Sand_TryAttachNativeWindow()
    {
        if (_fullscreenWindow == null) return;

        IntPtr handle = IntPtr.Zero;

        foreach (IntPtr candidate in Sand_GetUnityWindowHandles())
        {
            if (_previousHandles.Contains(candidate))
                continue;

            StringBuilder title = new(256);

            Sand_GetWindowText(
                candidate,
                title,
                title.Capacity);

            if (title.ToString() == _windowTitle)
            {
                handle = candidate;
                break;
            }
        }

        if (handle == IntPtr.Zero)
        {
            IntPtr foreground = Sand_GetForegroundWindow();

            if (Sand_IsUnityWindow(foreground) &&
                !_previousHandles.Contains(foreground) &&
                EditorWindow.focusedWindow == _fullscreenWindow)
            {
                handle = foreground;
            }
        }

        if (handle == IntPtr.Zero)
        {
            if (EditorApplication.timeSinceStartup > _attachDeadline)
            {
                Sand_Close();

                Debug.LogWarning(
                    "Fullscreen: native window not found.");
            }

            return;
        }

        _windowHandle = handle;

        bool success = Sand_SetWindowPos(
            _windowHandle,
            HWND_TOPMOST,
            _monitorBounds.Left,
            _monitorBounds.Top,
            _monitorBounds.Width,
            _monitorBounds.Height,
            SWP_SHOWWINDOW | SWP_NOACTIVATE
        );

        if (!success)
        {
            Sand_Close();

            Debug.LogWarning(
                "Fullscreen: failed to resize native window.");

            return;
        }

        _topmost = true;
    }


    private static void Sand_UpdateWindowOrder(
        IntPtr foreground)
    {
        if (!Sand_IsWindow(_windowHandle) ||
            !Sand_IsUnityWindow(_windowHandle))
        {
            Sand_Close();
            return;
        }

        bool shouldBeTopmost = foreground == _windowHandle;

        if (_topmost == shouldBeTopmost) return;

        if (shouldBeTopmost)
        {
            _topmost = Sand_SetWindowPos(
                _windowHandle,
                HWND_TOPMOST,
                _monitorBounds.Left,
                _monitorBounds.Top,
                _monitorBounds.Width,
                _monitorBounds.Height,
                SWP_NOACTIVATE | SWP_SHOWWINDOW
            );
        }
        else
        {
            bool success = Sand_SetWindowPos(
                _windowHandle,
                HWND_NOTOPMOST,
                0, 0, 0, 0,
                SWP_NOMOVE |
                SWP_NOSIZE |
                SWP_NOACTIVATE
            );

            if (success) _topmost = false;
        }
    }


    private static void Sand_HideToolbar(
        EditorWindow window)
    {
        if (window.GetType() != _gameViewType)
            return;

        var property = window.GetType().GetProperty(
            "showToolbar",
            Flags);

        if (property != null && property.CanWrite)
        {
            try
            {
                property.SetValue(window, false);
            }
            catch (Exception)
            {
                Debug.LogWarning(
                    "Fullscreen: Game View toolbar cannot be hidden.");
            }
        }

        window.Repaint();
    }


    private static bool Sand_IsKeyDown(
        int key)
    {
        return (Sand_GetAsyncKeyState(key) & 0x8000) != 0;
    }


    private static bool Sand_IsUnityWindow(
        IntPtr handle)
    {
        if (handle == IntPtr.Zero) return false;

        Sand_GetWindowThreadProcessId(
            handle,
            out uint processId);

        return processId == _processId;
    }


    private static HashSet<IntPtr> Sand_GetUnityWindowHandles()
    {
        HashSet<IntPtr> handles = new();

        Sand_EnumWindows((handle, parameter) =>
        {
            if (Sand_IsUnityWindow(handle))
                handles.Add(handle);

            return true;
        }, IntPtr.Zero);

        return handles;
    }


    private static bool Sand_TryGetMonitorBounds(
        out RECT bounds)
    {
        bounds = default;

        if (!Sand_GetCursorPos(out POINT cursor))
            return false;

        IntPtr monitor = Sand_MonitorFromPoint(cursor, 2);

        MONITORINFO info = new()
        {
            Size = Marshal.SizeOf(typeof(MONITORINFO))
        };

        if (!Sand_GetMonitorInfo(monitor, ref info))
            return false;

        bounds = info.Monitor;

        return true;
    }

    #endregion


    #region Shell - Covered views

    private static void Shell_UpdateCoveredViews(
        IntPtr foreground)
    {
        if (!OptimizeCoveredViews || _unsupported)
            return;

        if (_fullscreenWindow == null ||
            _windowHandle == IntPtr.Zero ||
            foreground != _windowHandle ||
            EditorWindow.focusedWindow != _fullscreenWindow)
        {
            if (_suspended)
                Shell_RestoreViews();

            return;
        }

        if (_suspended) return;

        try
        {
            if (Draw == null || ActiveTab == null)
                throw new MissingMemberException(
                    "HostView API unavailable");

            _skipDraw ??= Delegate.CreateDelegate(
                Draw.FieldType,
                ((Action)Shell_SkipDraw).Method);

            Rect cover = _fullscreenWindow.position;

            foreach (var view in
                Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (view == null ||
                    view == _fullscreenWindow)
                    continue;

                if (view.GetType() != _gameViewType &&
                    view.GetType() != typeof(SceneView))
                    continue;

                if (!view.docked) continue;

                Rect r = view.position;

                if (r.width <= 0 ||
                    r.height <= 0 ||
                    r.xMin < cover.xMin ||
                    r.yMin < cover.yMin ||
                    r.xMax > cover.xMax ||
                    r.yMax > cover.yMax)
                    continue;

                var host = Parent.GetValue(view)
                    as UnityEngine.Object;

                if (host == null ||
                    !ReferenceEquals(ActiveTab.GetValue(host), view))
                    continue;

                if (Draw.GetValue(host) is not Delegate original ||
                    !ReferenceEquals(original.Target, view) ||
                    original.GetInvocationList().Length != 1)
                    continue;

                Suspended.Add((view, host, original));

                Draw.SetValue(host, _skipDraw);
            }

            _suspended = true;
        }
        catch (Exception e)
        {
            _unsupported = true;

            Shell_RestoreViews();

            Debug.LogWarning(
                "CETF: optimization disabled. " +
                e.Message);
        }
    }


    private static void Shell_RestoreViews()
    {
        _suspended = false;

        foreach (var (view, host, original) in Suspended)
        {
            try
            {
                if (host == null || view == null)
                    continue;

                if (!ReferenceEquals(
                    Draw.GetValue(host), _skipDraw))
                    continue;

                if (!ReferenceEquals(
                    ActiveTab.GetValue(host), view))
                    continue;

                Draw.SetValue(host, original);

                view.Repaint();
            }
            catch (Exception e)
            {
                _unsupported = true;

                Debug.LogWarning(
                    "CETF: could not restore OnGUI. " +
                    e.Message);
            }
        }

        Suspended.Clear();
    }


    private static void Shell_SkipDraw() { }

    #endregion


    #region Win32

    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_SHOWWINDOW = 0x0040;

    private static readonly IntPtr HWND_TOPMOST = new(-1);
    private static readonly IntPtr HWND_NOTOPMOST = new(-2);


    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }


    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;

        public readonly int Width => Right - Left;
        public readonly int Height => Bottom - Top;
    }


    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int Size;
        public RECT Monitor;
        public RECT WorkArea;
        public uint Flags;
    }


    private delegate bool EnumWindowsProc(
        IntPtr handle,
        IntPtr parameter);


    [DllImport("user32.dll",
        EntryPoint = "GetAsyncKeyState",
        ExactSpelling = true)]
    private static extern short Sand_GetAsyncKeyState(
        int key);


    [DllImport("user32.dll",
        EntryPoint = "GetForegroundWindow",
        ExactSpelling = true)]
    private static extern IntPtr Sand_GetForegroundWindow();


    [DllImport("user32.dll",
        EntryPoint = "GetWindowThreadProcessId",
        ExactSpelling = true)]
    private static extern uint Sand_GetWindowThreadProcessId(
        IntPtr handle,
        out uint processId);


    [DllImport("user32.dll",
        EntryPoint = "IsWindow",
        ExactSpelling = true)]
    private static extern bool Sand_IsWindow(
        IntPtr handle);


    [DllImport("user32.dll",
        EntryPoint = "EnumWindows",
        ExactSpelling = true)]
    private static extern bool Sand_EnumWindows(
        EnumWindowsProc callback,
        IntPtr parameter);


    [DllImport("user32.dll",
        EntryPoint = "GetWindowTextW",
        ExactSpelling = true,
        CharSet = CharSet.Unicode)]
    private static extern int Sand_GetWindowText(
        IntPtr handle,
        StringBuilder text,
        int maxCount);


    [DllImport("user32.dll",
        EntryPoint = "SetWindowPos",
        ExactSpelling = true)]
    private static extern bool Sand_SetWindowPos(
        IntPtr handle,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);


    [DllImport("user32.dll",
        EntryPoint = "GetCursorPos",
        ExactSpelling = true)]
    private static extern bool Sand_GetCursorPos(
        out POINT point);


    [DllImport("user32.dll",
        EntryPoint = "MonitorFromPoint",
        ExactSpelling = true)]
    private static extern IntPtr Sand_MonitorFromPoint(
        POINT point,
        uint flags);


    [DllImport("user32.dll",
        EntryPoint = "GetMonitorInfoW",
        ExactSpelling = true)]
    private static extern bool Sand_GetMonitorInfo(
        IntPtr monitor,
        ref MONITORINFO info);

    #endregion

}

#endif