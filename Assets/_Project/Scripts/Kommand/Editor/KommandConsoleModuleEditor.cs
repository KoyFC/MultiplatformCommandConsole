using UnityEditor;

[CustomEditor(typeof(KommandConsoleModule), true)]
[CanEditMultipleObjects]
public sealed class KommandConsoleModuleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUILayout.HelpBox($"Optional: {((KommandConsoleModule)target).OptionalNote}", MessageType.Info);
        DrawDefaultInspector();
    }
}
