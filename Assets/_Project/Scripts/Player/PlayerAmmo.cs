using System;
using UnityEngine;

public class PlayerAmmo : MonoBehaviour
{
    [SerializeField] private AmmoPickup m_PickupPrefab;
    [SerializeField, Min(0)] private int m_Ammo = 50;
    [SerializeField, Min(1)] private int m_MaxAmmo = 200;

    public int Ammo => m_Ammo;
    public event Action OnAmmoChanged;

    public bool TryUse()
    {
        if (m_Ammo <= 0) return false;

        m_Ammo--;
        OnAmmoChanged?.Invoke();
        return true;
    }

    public void Add(int amount)
    {
        m_Ammo = Mathf.Min(m_Ammo + amount, m_MaxAmmo);
        OnAmmoChanged?.Invoke();
    }

    public bool TryKill(Collider target)
    {
        KommandEntity entity = target.GetComponentInParent<KommandEntity>();
        if (entity == null || entity.IsPlayer) return false;

        // Destroy waits until the end of the frame, and a second hit would drop another pickup
        if (!entity.gameObject.activeSelf) return false;
        entity.gameObject.SetActive(false);

        DropPickup(entity.transform.position);
        Destroy(entity.gameObject);
        return true;
    }

    private void DropPickup(Vector3 position)
    {
        // Summoned entities can be in the air
        if (Physics.Raycast(position, Vector3.down, out RaycastHit hit, Mathf.Infinity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            position = hit.point;

        Instantiate(m_PickupPrefab, position, Quaternion.identity);
    }
}
