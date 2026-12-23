using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public sealed class KommandAssetPostprocessor : AssetPostprocessor
{
    // Only used to create the registry when there is none. It can be moved anywhere afterwards
    // TODO: Move it out of _Project when Kommand is packaged (see README)
    private const string DEFAULT_REGISTRY_PATH = "Assets/_Project/ScriptableObjects/KommandRegistry.asset";

    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
    {
        bool assetsChanged = importedAssets.Concat(deletedAssets).Concat(movedAssets).Any(path => path.EndsWith(".asset"));

        if (assetsChanged || didDomainReload)
            UpdateRegistry();
    }

    [MenuItem("Tools/Kommand/Update Registry")]
    private static void UpdateRegistry()
    {
        if (!TryGetRegistry(out KommandRegistrySO registry)) return;

        List<KommandDefinitionSO> definitions = FindAssets<KommandDefinitionSO>()
            .OrderBy(definition => definition.PrimaryName)
            .ToList();

        if (registry.TrySetDefinitions(definitions))
        {
            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssetIfDirty(registry);
        }
    }

    private static bool TryGetRegistry(out KommandRegistrySO registry)
    {
        List<KommandRegistrySO> registries = FindAssets<KommandRegistrySO>().ToList();

        if (registries.Count > 1)
        {
            string paths = string.Join(", ", registries.Select(AssetDatabase.GetAssetPath));
            Debug.LogError($"There must be only one Kommand registry, found {registries.Count}: {paths}");
            registry = null;
            return false;
        }

        if (registries.Count == 1)
        {
            registry = registries[0];
            return true;
        }

        string folder = Path.GetDirectoryName(DEFAULT_REGISTRY_PATH);

        if (!AssetDatabase.IsValidFolder(folder))
        {
            Directory.CreateDirectory(folder);
            AssetDatabase.ImportAsset(folder);
        }

        registry = ScriptableObject.CreateInstance<KommandRegistrySO>();
        AssetDatabase.CreateAsset(registry, DEFAULT_REGISTRY_PATH);
        return true;
    }

    internal static IEnumerable<T> FindAssets<T>() where T : Object
    {
        return AssetDatabase.FindAssets($"t:{typeof(T).Name}")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<T>)
            .Where(asset => asset != null);
    }
}
