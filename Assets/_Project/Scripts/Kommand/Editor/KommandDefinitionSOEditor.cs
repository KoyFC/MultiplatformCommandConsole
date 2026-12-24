using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(KommandDefinitionSO))]
[CanEditMultipleObjects]
public sealed class KommandDefinitionSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        DrawGenerateParameters();
    }

    internal static void DrawGenerateParameters()
    {
        EditorGUILayout.Space();

        EditorGUILayout.HelpBox("Writes the parameter names of every Kommand as constants in KommandParameters.cs " +
            "so the code can use them. Unity recompiles if anything changed.", MessageType.Info);

        EditorGUILayout.HelpBox(KommandParametersGenerator.AutoGenerate
            ? "Auto-generate is on: it also runs when Unity loses focus."
            : "Auto-generate is off: use the button after changing a parameter. Turn it on in Tools > Kommand > Auto-Generate Parameters.",
            KommandParametersGenerator.AutoGenerate ? MessageType.Info : MessageType.Warning);

        if (GUILayout.Button("Generate Parameters"))
        {
            KommandParametersGenerator.Generate();
        }
    }
}
