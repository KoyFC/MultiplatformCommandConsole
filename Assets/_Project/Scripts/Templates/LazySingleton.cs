using UnityEngine;

// Dies with its scene and creates itself when first accessed
public abstract class LazySingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T s_Instance;

    public static T Instance
    {
        get
        {
            if (s_Instance == null)
            {
                s_Instance = FindAnyObjectByType<T>();
                if (s_Instance == null) s_Instance = new GameObject(typeof(T).Name).AddComponent<T>();
            }

            return s_Instance;
        }
    }

    public static bool InstanceExists => s_Instance != null;

    protected virtual void Awake()
    {
        if (s_Instance != null && s_Instance != this)
        {
            Debug.LogWarning($"Multiple instances of singleton {typeof(T).Name} detected. Destroying duplicate.", gameObject);
            Destroy(this);
            return;
        }

        s_Instance = this as T;
    }

    protected virtual void OnDestroy()
    {
        if (s_Instance == this) s_Instance = null;
    }
}
