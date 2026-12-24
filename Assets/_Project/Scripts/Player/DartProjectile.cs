using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class DartProjectile : MonoBehaviour
{
    private const float VIEW_HIT_RADIUS = 0.05f;
    private const float VIEW_HIT_DISTANCE = 10f; // Towards the camera and away from it, enough for the biggest enemy

    [SerializeField] private LayerMask m_EnemyLayers;
    [SerializeField] private float m_Speed = 15f;
    [SerializeField] private float m_Lifetime = 5f;
    [SerializeField] private float m_StuckLifetime = 3f;

    private Rigidbody m_Rigidbody;
    private Collider m_Collider;
    private Transform m_Camera;
    private Vector3 m_LastPosition;
    private bool m_HasHit;
    private int m_Damage;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Collider = GetComponent<Collider>();
        m_Camera = Camera.main.transform;
    }

    public void Launch(int damage, float rangeMultiplier)
    {
        m_Damage = damage;
        m_LastPosition = transform.position;

        // A reused dart may still be stuck from its last throw
        m_HasHit = false;
        m_Collider.enabled = true;
        m_Rigidbody.isKinematic = false;
        m_Rigidbody.angularVelocity = Vector3.zero;

        // It falls in the same time, so the range grows as much as the speed
        m_Rigidbody.linearVelocity = transform.forward * (m_Speed * rangeMultiplier);
        StartCoroutine(ReleaseAfter(m_Lifetime));
    }

    private void FixedUpdate()
    {
        if (m_HasHit || TryHitInView() || m_Rigidbody.linearVelocity.sqrMagnitude < 0.01f) return;

        // The tip follows the arc
        m_Rigidbody.MoveRotation(Quaternion.LookRotation(m_Rigidbody.linearVelocity));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (m_HasHit) return;

        IDamageable target = collision.collider.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            Hit(target);
            return;
        }

        if (TryHitInView()) return;
        m_HasHit = true;
        ImpactAudio.Play(ImpactSound.DartStick);

        // Stays stuck in the ground or the wall for a while
        m_Collider.enabled = false;
        m_Rigidbody.isKinematic = true;
        StopAllCoroutines();
        StartCoroutine(ReleaseAfter(m_StuckLifetime));
    }

    // The enemies float and the camera looks down, so a dart that crosses one on the screen may be passing behind it
    private bool TryHitInView()
    {
        Vector3 position = m_Rigidbody.position;
        Vector3 offset = m_Camera.forward * VIEW_HIT_DISTANCE;
        bool hasHit = Physics.CapsuleCast(m_LastPosition - offset, position - offset, VIEW_HIT_RADIUS, m_Camera.forward,
            out RaycastHit hit, VIEW_HIT_DISTANCE * 2f, m_EnemyLayers, QueryTriggerInteraction.Ignore);
        m_LastPosition = position;

        if (!hasHit || !hit.collider.TryGetComponent(out IDamageable target)) return false;

        Hit(target);
        return true;
    }

    private void Hit(IDamageable target)
    {
        m_HasHit = true;
        target.TakeDamage(m_Damage);
        PrefabPool.Release(this);
    }

    // Deactivating the dart also stops this, so an old timer can't release a reused one
    private IEnumerator ReleaseAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        PrefabPool.Release(this);
    }
}
