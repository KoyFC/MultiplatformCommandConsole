using UnityEngine;
using UnityEngine.Rendering;

// URP's Rendering Debugger opens with Ctrl+Backspace, which deletes a word in the console
public static class RenderingDebuggerBlocker
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        // Release builds don't have the debugger, and enabling it again would add it
        if (!Debug.isDebugBuild) return;

        // If domain reload is disabled, it could already be subscribed
        KommandConsole.OnOpenChanged -= OnConsoleOpenChanged;
        KommandConsole.OnOpenChanged += OnConsoleOpenChanged;
    }

    private static void OnConsoleOpenChanged(bool open)
    {
        DebugManager.instance.enableRuntimeUI = !open;
    }
}
