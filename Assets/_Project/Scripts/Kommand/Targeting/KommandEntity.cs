using UnityEngine;

// Only GameObjects with this component can be targeted, so selectors never pick lights, cameras, UI or the children of an entity
[DisallowMultipleComponent]
public sealed class KommandEntity : MonoBehaviour
{
    [SerializeField] private bool m_IsPlayer;

    public bool IsPlayer => m_IsPlayer;

    private void OnEnable()
    {
        KommandEntityRegistry.Register(this);
    }

    private void OnDisable()
    {
        KommandEntityRegistry.Unregister(this);
    }
}
