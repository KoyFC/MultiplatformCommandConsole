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

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Collider = GetComponent<Collider>();
    }

    public void Launch(Collider thrower)
    {
        Physics.IgnoreCollision(m_Collider, thrower);
        m_Rigidbody.linearVelocity = transform.forward * m_Speed;
        Destroy(gameObject, m_Lifetime);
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

        KommandEntity entity = collision.collider.GetComponentInParent<KommandEntity>();
        if (entity != null && !entity.IsPlayer)
        {
            Destroy(entity.gameObject);
            Destroy(gameObject);
            return;
        }

        // Stays stuck in the ground or the wall for a while
        m_Collider.enabled = false;
        m_Rigidbody.isKinematic = true;
        Destroy(gameObject, m_StuckLifetime);
    }
}
