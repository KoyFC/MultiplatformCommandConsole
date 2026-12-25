using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int m_Amount = 20;

    private void OnEnable()
    {
        AmmoPickupManager.Instance.Add(this);
    }

    private void OnDisable()
    {
        if (AmmoPickupManager.InstanceExists) AmmoPickupManager.Instance.Remove(this);
    }

    public void Collect(PlayerAmmo ammo)
    {
        ammo.Add(m_Amount);
        PrefabPool.Release(this);
    }
}
