using UnityEngine;

public class AmmoDrop : MonoBehaviour
{
    [SerializeField] private AmmoPickup m_PickupPrefab;
    [SerializeField, Range(0f, 1f)] private float m_Chance = 0.25f;
    [SerializeField] private LayerMask m_GroundLayers; // Without enemies, or the pickup could land on one

    public void TryDrop()
    {
        if (Random.value >= m_Chance) return;

        // Enemies float and the pickup has to be on the ground
        Vector3 position = transform.position;
        if (Physics.Raycast(position, Vector3.down, out RaycastHit hit, Mathf.Infinity, m_GroundLayers, QueryTriggerInteraction.Ignore))
            position = hit.point;

        PrefabPool.Get(m_PickupPrefab, position, Quaternion.identity);
    }
}
