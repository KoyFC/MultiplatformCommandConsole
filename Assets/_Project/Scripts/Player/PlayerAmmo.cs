using System;
using UnityEngine;

public class PlayerAmmo : MonoBehaviour
{
    [SerializeField, Min(0)] private int m_Ammo = 50;
    [SerializeField, Min(1)] private int m_MaxAmmo = 200;

    public int Ammo => m_Ammo;
    public int MaxAmmo => m_MaxAmmo;
    public bool IsInfinite { get; set; }
    public event Action OnAmmoChanged;

    public bool TryUse()
    {
        if (IsInfinite) return true;
        if (m_Ammo <= 0) return false;

        SetAmmo(m_Ammo - 1);
        return true;
    }

    public void Add(int amount)
    {
        SetAmmo(m_Ammo + amount);
    }

    public void SetAmmo(int ammo)
    {
        m_Ammo = Mathf.Clamp(ammo, 0, m_MaxAmmo);
        OnAmmoChanged?.Invoke();
    }
}
