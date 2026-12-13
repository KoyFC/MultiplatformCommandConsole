using System.Reflection;
using UnityEngine;
#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Callbacks;
#endif

public static class KommandLog
{
    /// <summary>
    /// In the editor, the error links to the handler's line, and double click opens it.
    /// </summary>
    public static void HandlerError(string message, MethodInfo handler)
    {
#if UNITY_EDITOR
        message += GetSourceLink(handler);
#endif
        Debug.LogError(message);
    }

#if UNITY_EDITOR
    private static readonly Regex s_SourceLinkRegex = new Regex("<a href=\"(.+?)\" line=\"(\\d+)\">");

    // Assumes the script is named like the handler's class
    private static string GetSourceLink(MethodInfo handler)
    {
        string className = handler.DeclaringType.Name;
        string path = AssetDatabase.FindAssets($"t:MonoScript {className}")
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(scriptPath => Path.GetFileNameWithoutExtension(scriptPath) == className);

        if (path == null) return string.Empty;

        int line = Array.FindIndex(File.ReadAllLines(path), sourceLine => sourceLine.Contains($" {handler.Name}(")) + 1;
        return $"\n<a href=\"{path}\" line=\"{line}\">{path}:{line}</a>";
    }

    // Double click opens this file, where the error is logged, so it is redirected to the link of the selected log
    [OnOpenAsset]
    private static bool OpenSourceLink(EntityId entityId, int line)
    {
        if (!AssetDatabase.GetAssetPath(entityId).EndsWith($"/{nameof(KommandLog)}.cs")) return false;

        Match link = s_SourceLinkRegex.Match(GetSelectedConsoleText() ?? string.Empty);
        return link.Success && AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(link.Groups[1].Value), int.Parse(link.Groups[2].Value));
    }

    // TODO: Reads ConsoleWindow internals, check it after upgrading Unity
    private static string GetSelectedConsoleText()
    {
        Type consoleType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ConsoleWindow");
        object console = consoleType?.GetField("ms_ConsoleWindow", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null);
        return consoleType?.GetField("m_ActiveText", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(console) as string;
    }
#endif
}
