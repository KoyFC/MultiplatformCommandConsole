using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int m_Amount = 20;
    [SerializeField] private float m_SpinSpeed = 90f; // Degrees per second

    private bool m_IsTaken;

    private void OnEnable()
    {
        m_IsTaken = false;
    }

    private void Update()
    {
        transform.Rotate(0f, m_SpinSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (m_IsTaken || !other.TryGetComponent(out PlayerAmmo ammo)) return;
        m_IsTaken = true;

        ammo.Add(m_Amount);
        PrefabPool.Release(this);
    }
}
