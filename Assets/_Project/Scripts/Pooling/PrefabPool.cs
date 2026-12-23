using System.Collections.Generic;
using UnityEngine;

// Lives in the scene, so a reload discards the pooled objects too
public class PrefabPool : LazySingleton<PrefabPool>
{
    private readonly Dictionary<Component, Stack<Component>> m_FreeByPrefab = new Dictionary<Component, Stack<Component>>();
    private readonly Dictionary<Component, Stack<Component>> m_FreeByInstance = new Dictionary<Component, Stack<Component>>();

    public static T Get<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        return Instance.GetInstance(prefab, position, rotation);
    }

    // Takes the same component that Get returned
    public static void Release(Component instance)
    {
        // Already released, a second push would give it to two owners
        if (!instance.gameObject.activeSelf) return;
        instance.gameObject.SetActive(false);

        if (InstanceExists && Instance.m_FreeByInstance.TryGetValue(instance, out Stack<Component> free))
            free.Push(instance);
        else
            Destroy(instance.gameObject); // Placed in the scene by hand
    }

    private T GetInstance<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        if (!m_FreeByPrefab.TryGetValue(prefab, out Stack<Component> free))
        {
            free = new Stack<Component>();
            m_FreeByPrefab.Add(prefab, free);
        }

        if (free.Count == 0)
        {
            T created = Instantiate(prefab, position, rotation, transform);
            m_FreeByInstance.Add(created, free);
            return created;
        }

        // Moved before it is active, or its Rigidbody would interpolate from the old position
        T instance = (T)free.Pop();
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.gameObject.SetActive(true);
        return instance;
    }
}
