using UnityEditor;

[CustomEditor(typeof(KommandRegistrySO))]
public sealed class KommandRegistrySOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // The list fills itself, so it is only shown
        using (new EditorGUI.DisabledScope(true))
        {
            DrawDefaultInspector();
        }

        KommandDefinitionSOEditor.DrawGenerateParameters();
    }
}
