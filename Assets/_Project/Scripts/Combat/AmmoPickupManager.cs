using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Spins and collects all the ammo pickups in a single loop
public class AmmoPickupManager : LazySingleton<AmmoPickupManager>
{
    private const int MAX_PICKUPS = 40;
    private const float SPIN_SPEED = 90f; // Degrees per second
    private const float PICKUP_RADIUS = 0.6f;
    private const float PICKUP_HEIGHT = 0.4f;

    private readonly List<AmmoPickup> m_Pickups = new List<AmmoPickup>(); // From oldest to newest
    private Collider m_PlayerCollider;
    private PlayerAmmo m_PlayerAmmo;
    private PlayerDoomMode m_PlayerDoomMode;
    private float m_Angle;

    public void Add(AmmoPickup pickup)
    {
        m_Pickups.Add(pickup);
        if (m_Pickups.Count > MAX_PICKUPS) PrefabPool.Release(m_Pickups[0]);
    }

    public void Remove(AmmoPickup pickup)
    {
        m_Pickups.Remove(pickup);
    }

    private void Update()
    {
        if (m_PlayerCollider == null && !TryFindPlayer()) return;

        // They are only visible in doom mode
        bool isSpinning = m_PlayerDoomMode.IsActive;
        m_Angle = Mathf.Repeat(m_Angle + SPIN_SPEED * Time.deltaTime, 360f);
        Quaternion rotation = Quaternion.Euler(0f, m_Angle, 0f);
        Bounds player = m_PlayerCollider.bounds;

        // Backwards, collecting one removes it from the list
        for (int i = m_Pickups.Count - 1; i >= 0; i--)
        {
            AmmoPickup pickup = m_Pickups[i];
            Transform pickupTransform = pickup.transform;
            if (isSpinning) pickupTransform.localRotation = rotation;

            Vector3 center = pickupTransform.position + Vector3.up * PICKUP_HEIGHT;
            if (player.SqrDistance(center) <= PICKUP_RADIUS * PICKUP_RADIUS) pickup.Collect(m_PlayerAmmo);
        }
    }

    private bool TryFindPlayer()
    {
        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        if (player == null) return false;

        m_PlayerCollider = player.GetComponent<Collider>();
        m_PlayerAmmo = player.GetComponent<PlayerAmmo>();
        m_PlayerDoomMode = player.GetComponent<PlayerDoomMode>();
        return true;
    }
}
