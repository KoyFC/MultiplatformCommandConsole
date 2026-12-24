using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class DartProjectile : MonoBehaviour
{
    [SerializeField] private float m_Speed = 15f;
    [SerializeField] private float m_Lifetime = 5f;
    [SerializeField] private float m_StuckLifetime = 3f;

    private Rigidbody m_Rigidbody;
    private Collider m_Collider;
    private bool m_HasHit;
    private int m_Damage;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Collider = GetComponent<Collider>();
    }

    public void Launch(int damage, float rangeMultiplier)
    {
        m_Damage = damage;

        // A reused dart may still be stuck from its last throw
        m_HasHit = false;
        m_Collider.enabled = true;
        m_Rigidbody.isKinematic = false;
        m_Rigidbody.angularVelocity = Vector3.zero;

        // It falls in the same time, so the range grows as much as the speed
        m_Rigidbody.linearVelocity = transform.forward * (m_Speed * rangeMultiplier);
        StartCoroutine(ReleaseAfter(m_Lifetime));
    }

    // The tip follows the arc
    private void FixedUpdate()
    {
        if (m_HasHit || m_Rigidbody.linearVelocity.sqrMagnitude < 0.01f) return;

        m_Rigidbody.MoveRotation(Quaternion.LookRotation(m_Rigidbody.linearVelocity));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (m_HasHit) return;
        m_HasHit = true;

        IDamageable target = collision.collider.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            target.TakeDamage(m_Damage);
            PrefabPool.Release(this);
            return;
        }

        // Stays stuck in the ground or the wall for a while
        m_Collider.enabled = false;
        m_Rigidbody.isKinematic = true;
        StopAllCoroutines();
        StartCoroutine(ReleaseAfter(m_StuckLifetime));
    }

    // Deactivating the dart also stops this, so an old timer can't release a reused one
    private IEnumerator ReleaseAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        PrefabPool.Release(this);
    }
}
