#region CETF - Documentation

// ============================================================
// CETF Pocket Full Screen Editor
// ============================================================
//
// Author  : PixeledFankon
// Version : 0.2.0.a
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
// - Windows, plus experimental macOS and Linux support.
// - On macOS/Linux, desktop bounds, window stacking and system bars
//   depend on Unity and the window manager. Use Close to exit.
// - Only install one copy of this file under Assets/Editor/.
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
// Windows uses the monitor under the cursor. On macOS/Linux,
// CETF uses the desktop containing the active editor window.
// If the OS takes a shortcut, use Tools > CETF or remap it.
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
// Other preferences save immediately and apply across projects.
//
// Fullscreen Game View on Play opens Game View once on entering Play.
// On Play Mode Exit controls whether to close automatic windows,
// close any CETF window, or leave it open until manually dismissed.
// Restore Fullscreen After Script Reload is opt-in. It restores the
// window type, not the camera state, game state or an editor session.
// Recovery and manual close cancel any pending automatic opening.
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
// Turn off Optimize Covered Views in Preferences if drawing fails.
// Enable Debug Logging for state changes in the Unity Console.
// Tools > CETF > Log Diagnostics prints a single status report.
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


#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Reflection;
#if UNITY_EDITOR_WIN
using System.Runtime.InteropServices;
using System.Text;
#else
using CetfUI = UnityEngine.UIElements;
using UnityEngine.UIElements;
#endif
using UnityEngine;
using UnityEditor;


[InitializeOnLoad]
public static class CETF_PocketFullScreenEditor
{

    #region Sand - Core

    #region State and Settings

    private const string Version = "0.2.0.a";
    private const string Prefix = "CETF.PocketFullScreenEditor.v1.";
    private const string PrefStop = Prefix + "ExitPolicy";
    private const string PrefRestore = Prefix + "RestoreAfterReload";
    private const string ReloadKey = Prefix + "PendingReload";
    private const string PrefPlay = "CETF.PocketFullScreenEditor.v1.FullscreenOnPlay";
    private const string WindowPrefix = "CETF.PocketFullScreenEditor.Popup.";

    private const BindingFlags Flags =
        BindingFlags.Instance |
        BindingFlags.Public |
        BindingFlags.NonPublic;

    private enum ExitPolicy { CloseAutomaticOnly, AlwaysClose, KeepOpen }
    private static ExitPolicy _exitPolicy;
    private static bool _restore;
    private static bool _enteringPlay;
    private static bool _quitting;
    private static int[] _pendingRestore;
    private static double _restoreUntil;
    private static bool _playOpenPending;
    private static bool _openedByPlay;

    private static readonly Type _gameViewType;

    private static EditorWindow _fullscreenWindow;
    private static EditorWindow _previousWindow;

    private static string _windowTitle;
    private static Rect _bounds;
    private static bool _hasWindow;
    private static string _viewLabel;

    #endregion


    #region Editor Lifecycle

    static CETF_PocketFullScreenEditor()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            _gameViewType = assembly.GetType("UnityEditor.GameView");

            if (_gameViewType != null) break;
        }

        if (Application.isBatchMode) return;

        Pearl_LoadBindings();
        _debug = EditorPrefs.GetBool(PrefDebug, false);
        _optimize = EditorPrefs.GetBool(PrefOptimize, true);
        _restore = EditorPrefs.GetBool(PrefRestore, false);
        _exitPolicy = (ExitPolicy)Mathf.Clamp(EditorPrefs.GetInt(PrefStop, 0), 0, 2);

        _pendingRestore = SessionState.GetIntArray(ReloadKey, Array.Empty<int>());
        SessionState.EraseIntArray(ReloadKey);
        if (!_restore || _pendingRestore == null || _pendingRestore.Length != 5)
            _pendingRestore = null;

        EditorApplication.delayCall += Sand_AfterReload;
        EditorApplication.update += Sand_Update;
        EditorApplication.playModeStateChanged += Sand_PlayModeChanged;
        AssemblyReloadEvents.beforeAssemblyReload += Sand_BeforeReload;
        EditorApplication.quitting += Sand_Quit;
    }

    private static void Sand_Update()
    {
        if (_quitting) return;
        if (Wave_ProcessShortcuts(out IntPtr foreground)) return;

        if (_fullscreenWindow == null)
        {
            if (_hasWindow || _suspended) Sand_Close();
            else if (_pendingRestore != null) Sand_TryRestore();
            return;
        }

        Shell_UpdateCoveredViews(Wave_UpdateWindow(foreground));
    }

    private static void Sand_Quit()
    {
        _quitting = true;
        SessionState.EraseIntArray(ReloadKey);
        Sand_Close();
#if !UNITY_EDITOR_WIN
        Wave_Listen(null);
#endif
    }

    #endregion


    #region Fullscreen Windows

    private static void Sand_Toggle(Type viewType)
    {
        if (_fullscreenWindow != null) Sand_Close();
        else Sand_Open(viewType);
    }

    public static void Sand_Open(Type windowType)
    {
        Sand_OpenCore(windowType, false, null);
    }

    private static void Sand_OpenCore(Type windowType, bool automatic, int[] restore)
    {
        if (_quitting || Application.isBatchMode) return;
        if (windowType == null || !typeof(EditorWindow).IsAssignableFrom(windowType))
        {
            Debug.LogWarning("[CETF] Requested editor view is unavailable.");
            return;
        }

        Sand_Close();
        try
        {
            if (!Wave_GetBounds(restore))
            {
                Debug.LogWarning("[CETF] Could not determine display bounds.");
                return;
            }
            _previousWindow = EditorWindow.focusedWindow;
#if UNITY_EDITOR_WIN
            _previousHandles = Wave_GetUnityWindowHandles();
#endif
            _openedByPlay = automatic;
            _viewLabel = windowType == typeof(SceneView) ? "Scene View" : "Game View";
            _skipped = 0;
            _hasWindow = true;
            _fullscreenWindow = (EditorWindow)
                ScriptableObject.CreateInstance(windowType);

            _windowTitle = WindowPrefix +
                Guid.NewGuid().ToString("N");

            _fullscreenWindow.name = _windowTitle;

            _fullscreenWindow.titleContent =
                new GUIContent(_windowTitle);

            _fullscreenWindow.minSize = Vector2.one;
            _fullscreenWindow.maxSize = new Vector2(20000, 20000);

            _fullscreenWindow.position = _bounds;
            _fullscreenWindow.ShowPopup();
#if !UNITY_EDITOR_WIN
            _fullscreenWindow.position = _bounds;
            Pearl_AddExitButton(_fullscreenWindow);
#endif

            Sand_ExcludeFromLayout(_fullscreenWindow);

            Sand_HideToolbar(_fullscreenWindow);

            _fullscreenWindow.titleContent =
                new GUIContent(_windowTitle);

            _fullscreenWindow.Focus();

#if UNITY_EDITOR_WIN
            _attachDeadline =
                EditorApplication.timeSinceStartup + 2.0;

            Wave_TryAttachNativeWindow();
#else
            Wave_Listen(_fullscreenWindow);
#endif
            if (_debug && _fullscreenWindow != null)
                Pearl_Log($"Opened {_viewLabel} | Automatic: {automatic} | Bounds: {_bounds}");
        }
        catch (Exception exception)
        {
            Sand_Close();

            Debug.LogException(exception);
        }
    }

    public static void Sand_Close()
    {
        _pendingRestore = null;
        Sand_CancelPlayOpen();
        _openedByPlay = false;
        Shell_RestoreViews();
        if (_hasWindow && _debug)
            Pearl_Log($"Closed {_viewLabel} | Skipped OnGUI calls: {_skipped}");
        _skipped = 0;
        _hasWindow = false;
        Wave_ReleaseWindow();

        EditorWindow window = _fullscreenWindow;
        EditorWindow previous = _previousWindow;

        _fullscreenWindow = null;
        _previousWindow = null;
        _windowTitle = null;

        if (window != null) window.Close();

        if (!_quitting && previous != null && Wave_HasFocus())
        {
            previous.Focus();
#if !UNITY_EDITOR_WIN
            Wave_Listen(previous);
#endif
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

    #endregion


    #region Play Mode

    private static bool Sand_ShouldClose(bool automatic)
    {
        return _exitPolicy == ExitPolicy.AlwaysClose ||
               (_exitPolicy == ExitPolicy.CloseAutomaticOnly && automatic);
    }

    private static void Sand_CancelPlayOpen()
    {
        _playOpenPending = false;
        EditorApplication.delayCall -= Sand_OpenOnPlay;
    }

    private static void Sand_PlayModeChanged(PlayModeStateChange state)
    {
        Sand_CancelPlayOpen();
        _enteringPlay = state == PlayModeStateChange.ExitingEditMode;
        if (_enteringPlay)
        {
            _pendingRestore = null;
            return;
        }

        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            if (_fullscreenWindow != null || _pendingRestore != null ||
                !EditorPrefs.GetBool(PrefPlay, false))
                return;

            _playOpenPending = true;
            EditorApplication.delayCall += Sand_OpenOnPlay;
            return;
        }

        if (state != PlayModeStateChange.ExitingPlayMode &&
            state != PlayModeStateChange.EnteredEditMode) return;

        if (_pendingRestore != null && _pendingRestore[2] == 1)
        {
            if (Sand_ShouldClose(_pendingRestore[1] == 1)) _pendingRestore = null;
            else _pendingRestore[1] = 0;
        }
        if (_hasWindow && Sand_ShouldClose(_openedByPlay)) Sand_Close();
        else _openedByPlay = false;
    }

    private static void Sand_OpenOnPlay()
    {
        if (!_playOpenPending) return;
        _playOpenPending = false;

        if (!EditorApplication.isPlaying ||
            !EditorApplication.isPlayingOrWillChangePlaymode ||
            _fullscreenWindow != null || _pendingRestore != null ||
            !EditorPrefs.GetBool(PrefPlay, false) || !Wave_HasFocus())
            return;

        Sand_OpenCore(_gameViewType, true, null);
    }

    #endregion


    #region Script Reload

    private static void Sand_BeforeReload()
    {
        SessionState.EraseIntArray(ReloadKey);
        int[] snapshot = null;
        if (!_quitting && !_enteringPlay && _restore && _fullscreenWindow != null)
        {
            int kind = _fullscreenWindow.GetType() == typeof(SceneView) ? 2 : 1;
            Wave_GetMonitorCenter(out int x, out int y);
            snapshot = new[] { kind, _openedByPlay ? 1 : 0,
                EditorApplication.isPlaying ? 1 : 0, x, y };
        }

        // Store a request only after a clean close. Never serialize a native handle.
        Sand_Close();
#if !UNITY_EDITOR_WIN
        Wave_Listen(null);
#endif
        if (snapshot != null)
        {
            SessionState.SetIntArray(ReloadKey, snapshot);
            Pearl_Log("Saved fullscreen state before script reload.");
        }
    }

    private static void Sand_AfterReload()
    {
        if (_quitting || !Sand_CloseOrphans())
        {
            _pendingRestore = null;
            return;
        }
        if (_pendingRestore != null)
            _restoreUntil = EditorApplication.timeSinceStartup + 30.0;
    }

    private static void Sand_TryRestore()
    {
        if (_pendingRestore == null || _restoreUntil == 0) return;

        if (!_restore || _quitting || _fullscreenWindow != null ||
            EditorApplication.timeSinceStartup >= _restoreUntil)
        {
            _pendingRestore = null;
            Pearl_Log("Restore request canceled or expired.");
            return;
        }
        if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
            !Wave_HasFocus() || EditorGUIUtility.editingTextField ||
            EditorApplication.isPlaying != EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        int[] saved = _pendingRestore;
        _pendingRestore = null;
        if (saved[0] != 1 && saved[0] != 2) return;

        bool automatic = saved[1] == 1;
        if (saved[2] == 1 && !EditorApplication.isPlaying)
        {
            if (Sand_ShouldClose(automatic)) return;
            automatic = false;
        }

        Pearl_Log("Restoring fullscreen after script reload.");
        Sand_OpenCore(saved[0] == 1 ? _gameViewType : typeof(SceneView), automatic, saved);
    }

    #endregion


    #region Recovery

    private static void Sand_Recover()
    {
        Pearl_Log("Recovery requested.");
        Wave_ResetInput();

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


    private static bool Sand_CloseOrphans()
    {
        if (Application.isBatchMode) return false;
        bool clear = true;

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
                if (view != null) clear = false;
            }
            catch (Exception e)
            {
                clear = false;
                Debug.LogWarning(
                    "CETF: could not recover a popup. " + e.Message);
            }
        }
        return clear;
    }

    #endregion

    #endregion


    #region Shell - Optimization

    #region State

    private const string PrefOptimize = Prefix + "OptimizeCoveredViews";
    private static bool _optimize;
    private static int _skipped;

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


    #region Covered Views

    private static void Shell_UpdateCoveredViews(bool active)
    {
        if (!_optimize || _unsupported || !active || _fullscreenWindow == null ||
            EditorWindow.focusedWindow != _fullscreenWindow)
        {
            if (_suspended) Shell_RestoreViews();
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
            if (_debug) Pearl_Log($"Suspended covered tabs: {Suspended.Count}");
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

    private static void Shell_SkipDraw()
    {
        if (_debug && _skipped < int.MaxValue) _skipped++;
    }

    #endregion


    #region Restore Views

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

    #endregion

    #endregion


    #region Wave - Platform

    #region Input and Window State

    private const int VK_F11 = 0x7A;
    private const int VK_F12 = 0x7B;

    private const int Ctrl = 1 << 8;
    private const int Shift = 1 << 9;
    private const int Alt = 1 << 10;

    private const int Recovery = Ctrl | Shift | VK_F12;

    private static int _gameKey;
    private static int _sceneKey;

#if UNITY_EDITOR_WIN
    private static bool _gameHeld;
    private static bool _sceneHeld;
    private static bool _recoveryHeld;
    private static bool _rearm = true;

    private static readonly uint _processId =
        (uint)System.Diagnostics.Process.GetCurrentProcess().Id;

    private static IntPtr _windowHandle;
    private static RECT _monitorBounds;

    private static HashSet<IntPtr> _previousHandles;

    private static double _attachDeadline;

    private static bool _topmost;
#else
    // Use editor-local events only. No system hotkeys or desktop preference changes.
    private static CetfUI.VisualElement _listening;
    private static readonly HashSet<KeyCode> _held = new();
    private static int _queuedBinding;
    private static bool _closeRequested;
#endif

    #endregion


    #region Shortcuts

    private static void Wave_ResetInput()
    {
#if UNITY_EDITOR_WIN
        _rearm = true;
#else
        _held.Clear();
#endif
    }

    private static bool Wave_ProcessShortcuts(out IntPtr foreground)
    {
#if UNITY_EDITOR_WIN
        foreground = Wave_GetForegroundWindow();

        bool focused = Wave_IsUnityWindow(foreground);

        if (focused)
        {
            int mods = Wave_Modifiers();

            bool rescue =
                Wave_IsKeyDown(VK_F12) &&
                mods == (Ctrl | Shift);

            bool recover = rescue && !_recoveryHeld;

            _recoveryHeld = rescue;

            if (recover)
            {
                Sand_Recover();
                return true;
            }

            bool game = Wave_IsKeyDown(_gameKey & 255);
            bool scene = Wave_IsKeyDown(_sceneKey & 255);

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

                return true;
            }

            _rearm = false;
        }
        else
        {
            _rearm = true;
            _recoveryHeld = false;
        }
#else
        foreground = IntPtr.Zero;
        Wave_Listen(EditorWindow.focusedWindow);
        if (!EditorApplication.isFocused) _held.Clear();
        if (_queuedBinding != 0)
        {
            int binding = _queuedBinding;
            _queuedBinding = 0;
            if (binding == Recovery) Sand_Recover();
            else if (_closeRequested) Sand_Close();
            else if (EditorApplication.isFocused)
                Sand_Toggle(binding == _gameKey ? _gameViewType : typeof(SceneView));
            _closeRequested = false;
            return true;
        }
#endif
        return false;
    }

    #endregion


    #region Focus and Window Management

    private static bool Wave_HasFocus()
    {
#if UNITY_EDITOR_WIN
        return Wave_IsUnityWindow(Wave_GetForegroundWindow());
#else
        return EditorApplication.isFocused;
#endif
    }

    private static bool Wave_UpdateWindow(IntPtr foreground)
    {
#if UNITY_EDITOR_WIN
        if (_windowHandle == IntPtr.Zero) Wave_TryAttachNativeWindow();
        else Wave_UpdateWindowOrder(foreground);
        return _windowHandle != IntPtr.Zero && foreground == _windowHandle;
#else
        return EditorApplication.isFocused;
#endif
    }

    private static void Wave_GetMonitorCenter(out int x, out int y)
    {
#if UNITY_EDITOR_WIN
        x = _monitorBounds.Left + _monitorBounds.Width / 2;
        y = _monitorBounds.Top + _monitorBounds.Height / 2;
#else
        x = Mathf.RoundToInt(_bounds.center.x);
        y = Mathf.RoundToInt(_bounds.center.y);
#endif
    }

    private static void Wave_ReleaseWindow()
    {
#if UNITY_EDITOR_WIN
        if (_windowHandle != IntPtr.Zero &&
            Wave_IsWindow(_windowHandle) &&
            Wave_IsUnityWindow(_windowHandle) &&
            _previousHandles != null &&
            !_previousHandles.Contains(_windowHandle))
        {
            Wave_SetWindowPos(
                _windowHandle,
                HWND_NOTOPMOST,
                0, 0, 0, 0,
                SWP_NOMOVE |
                SWP_NOSIZE |
                SWP_NOACTIVATE
            );
        }

        _windowHandle = IntPtr.Zero;
        _previousHandles = null;
        _topmost = false;
#else
        _queuedBinding = 0;
        _closeRequested = false;
#endif
    }

    #endregion

#if UNITY_EDITOR_WIN
    #region Windows Input

    private static int Wave_Modifiers()
    {
        int mods = 0;

        if (Wave_IsKeyDown(0x11)) mods |= Ctrl;
        if (Wave_IsKeyDown(0x10)) mods |= Shift;
        if (Wave_IsKeyDown(0x12)) mods |= Alt;

        if (Wave_IsKeyDown(0x5B) ||
            Wave_IsKeyDown(0x5C))
            mods |= 1 << 11;

        return mods;
    }

    private static bool Wave_IsKeyDown(
        int key)
    {
        return (Wave_GetAsyncKeyState(key) & 0x8000) != 0;
    }

    #endregion

    #region Windows and Monitors

    private static bool Wave_IsUnityWindow(
        IntPtr handle)
    {
        if (handle == IntPtr.Zero) return false;

        Wave_GetWindowThreadProcessId(
            handle,
            out uint processId);

        return processId == _processId;
    }


    private static HashSet<IntPtr> Wave_GetUnityWindowHandles()
    {
        HashSet<IntPtr> handles = new();

        Wave_EnumWindows((handle, parameter) =>
        {
            if (Wave_IsUnityWindow(handle))
                handles.Add(handle);

            return true;
        }, IntPtr.Zero);

        return handles;
    }


    private static bool Wave_GetBounds(int[] restore)
    {
        POINT cursor;
        if (restore != null)
            cursor = new POINT { X = restore[3], Y = restore[4] };
        else if (!Wave_GetCursorPos(out cursor))
            return false;

        IntPtr monitor = Wave_MonitorFromPoint(cursor, 2);
        MONITORINFO info = new() { Size = Marshal.SizeOf(typeof(MONITORINFO)) };
        if (!Wave_GetMonitorInfo(monitor, ref info)) return false;
        _monitorBounds = info.Monitor;
        float scale = Mathf.Max(EditorGUIUtility.pixelsPerPoint, 0.1f);
        _bounds = new Rect(_monitorBounds.Left / scale, _monitorBounds.Top / scale,
            _monitorBounds.Width / scale, _monitorBounds.Height / scale);
        return _monitorBounds.Width > 0 && _monitorBounds.Height > 0;
    }

    private static void Wave_TryAttachNativeWindow()
    {
        if (_fullscreenWindow == null) return;

        IntPtr handle = IntPtr.Zero;

        foreach (IntPtr candidate in Wave_GetUnityWindowHandles())
        {
            if (_previousHandles.Contains(candidate))
                continue;

            StringBuilder title = new(256);

            Wave_GetWindowText(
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
            IntPtr foreground = Wave_GetForegroundWindow();

            if (Wave_IsUnityWindow(foreground) &&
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

        bool success = Wave_SetWindowPos(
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


    private static void Wave_UpdateWindowOrder(
        IntPtr foreground)
    {
        if (!Wave_IsWindow(_windowHandle) ||
            !Wave_IsUnityWindow(_windowHandle))
        {
            Sand_Close();
            return;
        }

        bool shouldBeTopmost = foreground == _windowHandle;

        if (_topmost == shouldBeTopmost) return;

        if (shouldBeTopmost)
        {
            _topmost = Wave_SetWindowPos(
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
            bool success = Wave_SetWindowPos(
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
    private static extern short Wave_GetAsyncKeyState(
        int key);


    [DllImport("user32.dll",
        EntryPoint = "GetForegroundWindow",
        ExactSpelling = true)]
    private static extern IntPtr Wave_GetForegroundWindow();


    [DllImport("user32.dll",
        EntryPoint = "GetWindowThreadProcessId",
        ExactSpelling = true)]
    private static extern uint Wave_GetWindowThreadProcessId(
        IntPtr handle,
        out uint processId);


    [DllImport("user32.dll",
        EntryPoint = "IsWindow",
        ExactSpelling = true)]
    private static extern bool Wave_IsWindow(
        IntPtr handle);


    [DllImport("user32.dll",
        EntryPoint = "EnumWindows",
        ExactSpelling = true)]
    private static extern bool Wave_EnumWindows(
        EnumWindowsProc callback,
        IntPtr parameter);


    [DllImport("user32.dll",
        EntryPoint = "GetWindowTextW",
        ExactSpelling = true,
        CharSet = CharSet.Unicode)]
    private static extern int Wave_GetWindowText(
        IntPtr handle,
        StringBuilder text,
        int maxCount);


    [DllImport("user32.dll",
        EntryPoint = "SetWindowPos",
        ExactSpelling = true)]
    private static extern bool Wave_SetWindowPos(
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
    private static extern bool Wave_GetCursorPos(
        out POINT point);


    [DllImport("user32.dll",
        EntryPoint = "MonitorFromPoint",
        ExactSpelling = true)]
    private static extern IntPtr Wave_MonitorFromPoint(
        POINT point,
        uint flags);


    [DllImport("user32.dll",
        EntryPoint = "GetMonitorInfoW",
        ExactSpelling = true)]
    private static extern bool Wave_GetMonitorInfo(
        IntPtr monitor,
        ref MONITORINFO info);

    #endregion
#else
    #region macOS and Linux

    private static void Wave_Listen(EditorWindow window)
    {
        var next = window == null ? null : window.rootVisualElement;
        if (ReferenceEquals(_listening, next)) return;
        if (_listening != null)
        {
            _listening.UnregisterCallback<CetfUI.KeyDownEvent>(Wave_KeyDown, CetfUI.TrickleDown.TrickleDown);
            _listening.UnregisterCallback<CetfUI.KeyUpEvent>(Wave_KeyUp, CetfUI.TrickleDown.TrickleDown);
        }
        _listening = next;
        if (next == null) return;
        next.RegisterCallback<CetfUI.KeyDownEvent>(Wave_KeyDown, CetfUI.TrickleDown.TrickleDown);
        next.RegisterCallback<CetfUI.KeyUpEvent>(Wave_KeyUp, CetfUI.TrickleDown.TrickleDown);
    }

    private static int Wave_PortableKey(KeyCode code)
    {
        int k = (int)code;
        if (k >= (int)KeyCode.F1 && k <= (int)KeyCode.F12)
            return 0x70 + k - (int)KeyCode.F1;
        if (k >= (int)KeyCode.A && k <= (int)KeyCode.Z)
            return 'A' + k - (int)KeyCode.A;
        if (k >= (int)KeyCode.Alpha0 && k <= (int)KeyCode.Alpha9)
            return '0' + k - (int)KeyCode.Alpha0;
        return 0;
    }

    private static void Wave_KeyDown(CetfUI.KeyDownEvent e)
    {
        int key = Wave_PortableKey(e.keyCode);
        if (key == 0 || e.commandKey || !EditorApplication.isFocused) return;
        int binding = key | (e.ctrlKey ? Ctrl : 0) |
            (e.altKey ? Alt : 0) | (e.shiftKey ? Shift : 0);
        if (binding != Recovery && binding != _gameKey && binding != _sceneKey) return;
        if (binding != Recovery && _fullscreenWindow == null && EditorGUIUtility.editingTextField)
            return;

        // Never close an EditorWindow in the middle of its own UI event.
        if (binding == Recovery || (_held.Add(e.keyCode) && _queuedBinding == 0))
            _queuedBinding = binding;
    }

    private static void Wave_KeyUp(CetfUI.KeyUpEvent e) => _held.Remove(e.keyCode);

    private static bool Wave_GetBounds(int[] restore)
    {
        var current = EditorWindow.focusedWindow;
        Rect editor = current == null ? EditorGUIUtility.GetMainWindowPosition() : current.position;
        Vector2 point = restore == null ? editor.center : new Vector2(restore[3], restore[4]);
        _bounds = UnityEditorInternal.InternalEditorUtility.GetBoundsOfDesktopAtPoint(point);
        if (_bounds.width < 64 || _bounds.height < 64 || !_bounds.Contains(point))
            _bounds = UnityEditorInternal.InternalEditorUtility.GetBoundsOfDesktopAtPoint(editor.center);
        return _bounds.width >= 64 && _bounds.height >= 64;
    }

    #endregion
#endif

    #endregion


    #region Pearl - Interface

    #region Interface Settings

    private const string Repository =
        "https://github.com/PixeledFankon/CETF_Unity_Full_Screen_Editor_Extension";
    private const string PreferencesPath = "Preferences/CETF Pocket Full Screen";
    private const string PrefGame = "CETF.PocketFullScreenEditor.v1.Game";
    private const string PrefScene = "CETF.PocketFullScreenEditor.v1.Scene";
    private const string PrefDebug = Prefix + "Debug";

    private static readonly string[] ExitLabels =
        { "Close Automatic Only", "Always Close", "Keep Open" };
    private static readonly string[] KeyNames = Pearl_BuildKeyNames();

    private static bool _debug;
    private static int _draftGame;
    private static int _draftScene;

    #endregion

    #region Tools Menu

    [MenuItem("Tools/CETF/Fullscreen Game View", false, 10)]
    private static void Pearl_GameMenu() => Sand_Toggle(_gameViewType);

    [MenuItem("Tools/CETF/Fullscreen Scene View", false, 11)]
    private static void Pearl_SceneMenu() => Sand_Toggle(typeof(SceneView));

    [MenuItem("Tools/CETF/Close Fullscreen", false, 12)]
    private static void Pearl_CloseMenu() => Sand_Close();

    [MenuItem("Tools/CETF/Preferences", false, 30)]
    private static void Pearl_ShowPreferences()
    {
        SettingsService.OpenUserPreferences(PreferencesPath);
    }

    [MenuItem("Tools/CETF/Recover Fullscreen", false, 31)]
    private static void Pearl_RecoverMenu() => Sand_Recover();

    [MenuItem("Tools/CETF/GitHub Repository", false, 50)]
    private static void Pearl_Repository() => Application.OpenURL(Repository);

    [MenuItem("Tools/CETF/Report an Issue", false, 51)]
    private static void Pearl_Issue() => Application.OpenURL(Repository + "/issues/new");

    #endregion

    #region Key Bindings

    private static string[] Pearl_BuildKeyNames()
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


    private static int Pearl_KeyIndex(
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


    private static int Pearl_KeyCode(
        int index)
    {
        if (index < 12)
            return 0x70 + index;

        if (index < 38)
            return 'A' + index - 12;

        return '0' + index - 38;
    }


    private static string Pearl_Error(
        int game,
        int scene)
    {
        if (game == scene)
            return "Game View and Scene View need different shortcuts.";

        foreach (int binding in new[] { game, scene })
        {
            int key = binding & 255;

            if ((binding & ~(255 | Ctrl | Shift | Alt)) != 0 ||
                Pearl_KeyIndex(key) < 0)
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


    private static void Pearl_LoadBindings()
    {
        _gameKey = EditorPrefs.GetInt(PrefGame, VK_F11);
        _sceneKey = EditorPrefs.GetInt(PrefScene, VK_F12);

        if (Pearl_Error(_gameKey, _sceneKey) != null)
        {
            _gameKey = VK_F11;
            _sceneKey = VK_F12;
        }

        _draftGame = _gameKey;
        _draftScene = _sceneKey;
        Wave_ResetInput();
    }

    #endregion

    #region Preferences

    [SettingsProvider]
    private static SettingsProvider Pearl_SettingsProvider()
    {
        return new SettingsProvider(
            PreferencesPath,
            SettingsScope.User)
        {

            label = "CETF Pocket Full Screen",
            guiHandler = _ => Pearl_DrawPreferences(),
            keywords = new HashSet<string>
            {
                "CETF", "Fullscreen", "Shortcuts", "Play Mode", "Game", "Scene",
                "Optimization", "Diagnostics", "Restore", "Reload", "Stop"
            }
        };
    }

    private static void Pearl_DrawPreferences()
    {
        using (new EditorGUILayout.VerticalScope(
            EditorStyles.inspectorDefaultMargins))
        {
            _draftGame = Pearl_DrawBinding(
                "Game View",
                _draftGame);

            EditorGUILayout.Space();

            _draftScene = Pearl_DrawBinding(
                "Scene View",
                _draftScene);

            EditorGUILayout.Space();

            string error = Pearl_Error(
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

                        Pearl_LoadBindings();
                    }
                }

                if (GUILayout.Button("Reset to F11 / F12"))
                {
                    EditorPrefs.DeleteKey(PrefGame);
                    EditorPrefs.DeleteKey(PrefScene);

                    Pearl_LoadBindings();
                }

                GUILayout.FlexibleSpace();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Play Mode", EditorStyles.boldLabel);
            bool autoPlay = EditorPrefs.GetBool(PrefPlay, false);
            Pearl_DrawToggle("Fullscreen Game View on Play", PrefPlay, ref autoPlay);

            int policy = EditorGUILayout.Popup("On Play Mode Exit", (int)_exitPolicy, ExitLabels);
            if (policy != (int)_exitPolicy)
            {
                _exitPolicy = (ExitPolicy)policy;
                EditorPrefs.SetInt(PrefStop, policy);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Window", EditorStyles.boldLabel);
            if (Pearl_DrawToggle("Restore Fullscreen After Script Reload", PrefRestore, ref _restore)
                && !_restore)
                _pendingRestore = null;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Performance", EditorStyles.boldLabel);
            if (Pearl_DrawToggle("Optimize Covered Views", PrefOptimize, ref _optimize)
                && !_optimize)
                Shell_RestoreViews();
            if (_unsupported)
                EditorGUILayout.HelpBox("Optimization unavailable in this session.", MessageType.Warning);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Diagnostics", EditorStyles.boldLabel);
            Pearl_DrawToggle("Enable Debug Logging", PrefDebug, ref _debug);
            if (GUILayout.Button("Log Diagnostics")) Pearl_Diagnostics();

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "Recovery: Ctrl + Shift + F12 or Tools > CETF > Recover Fullscreen. " +
                "Only shortcut changes require Apply. Settings are shared across projects. " +
                "Other shortcuts may still fire.", MessageType.Info);
#if !UNITY_EDITOR_WIN
            EditorGUILayout.HelpBox(
                "Experimental desktop support. System panels may stay visible. " +
                "If a shortcut is unavailable, use Tools > CETF or the Close button.",
                MessageType.Info);
#endif
        }
    }

    private static bool Pearl_DrawToggle(string label, string key, ref bool value)
    {
        bool next = EditorGUILayout.ToggleLeft(label, value);
        if (next == value) return false;
        value = next;
        EditorPrefs.SetBool(key, next);
        return true;
    }

    private static int Pearl_DrawBinding(
        string label,
        int binding)
    {
        EditorGUILayout.LabelField(
            label,
            EditorStyles.boldLabel);

        using (new EditorGUILayout.HorizontalScope())
        {
            int index = EditorGUILayout.Popup(
                Pearl_KeyIndex(binding & 255),
                KeyNames,
                GUILayout.Width(80));

            int value = Pearl_KeyCode(index);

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

    #endregion

    #region Diagnostics

    [MenuItem("Tools/CETF/Log Diagnostics", false, 32)]
    private static void Pearl_Diagnostics()
    {
        string view = _fullscreenWindow == null ? "none" : _viewLabel;
        string optimization = _unsupported ? "unavailable" : _optimize ? "enabled" : "disabled";
        Debug.Log($"[CETF] {Version} | Unity {Application.unityVersion} | {Application.platform}" +
            $" | View: {view} | Automatic: {_openedByPlay} | Playing: {EditorApplication.isPlaying}" +
            $" | Exit: {_exitPolicy} | Restore: {_restore} | Logging: {_debug}" +
            $" | Optimization: {optimization} | Suspended tabs: {Suspended.Count}" +
            $" | Skipped OnGUI calls while logging: {_skipped}");
    }

    private static void Pearl_Log(string message)
    {
        if (_debug) Debug.Log("[CETF] " + message);
    }

    #endregion

#if !UNITY_EDITOR_WIN
    #region Fullscreen Close Button

    private static void Pearl_AddExitButton(EditorWindow window)
    {
        var close = new CetfUI.Button(() =>
        {
            _closeRequested = true;
            if (_queuedBinding == 0) _queuedBinding = -1;
        }) { text = "Close", tooltip = "Close CETF fullscreen" };
        close.style.position = CetfUI.Position.Absolute;
        close.style.right = 6;
        close.style.top = 6;
        close.style.opacity = 0.8f;
        window.rootVisualElement.Add(close);
        close.BringToFront();
    }

    #endregion
#endif

    #endregion

}

#endif
