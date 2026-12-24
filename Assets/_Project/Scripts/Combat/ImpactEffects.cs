using UnityEngine;

public class ImpactEffects : Singleton<ImpactEffects>
{
    private const float HIT_SIZE = 0.9f;
    private const float MIN_HIT_DISTANCE = 0.3f; // From the camera, past its near plane
    private const float MAX_BURST_RADIUS = 1.5f; // The biggest blimps would cover the whole screen

    [SerializeField] private ParticleSystem m_Bursts;

    private Transform m_Camera;

    protected override void Awake()
    {
        base.Awake();
        m_Camera = Camera.main.transform;
    }

    public static void PlayPop(Vector3 center, float radius)
    {
        if (Instance != null) Instance.Pop(center, radius);
    }

    public static void PlayHit(Collider target, Vector3 position)
    {
        if (Instance != null) Instance.Hit(target, position);
    }

    // Towards the point that was hit, but on the side of the collider the camera sees, or the model would hide it
    private void Hit(Collider target, Vector3 position)
    {
        Vector3 eye = m_Camera.position;
        Vector3 offset = position - eye;
        float distance = offset.magnitude;
        if (target.ClosestPoint(eye) == eye) distance = 0f;
        else if (target.Raycast(new Ray(eye, offset), out RaycastHit hit, distance)) distance = hit.distance;

        Burst(eye + offset.normalized * Mathf.Max(distance - HIT_SIZE * 0.5f, MIN_HIT_DISTANCE), HIT_SIZE);
    }

    private void Pop(Vector3 center, float radius)
    {
        Burst(TowardsCamera(center, radius), Mathf.Min(radius, MAX_BURST_RADIUS) * 2.6f);
    }

    private void Burst(Vector3 position, float size)
    {
        ParticleSystem.EmitParams burst = new ParticleSystem.EmitParams
        {
            position = position,
            startSize = size,
            rotation = Random.Range(0f, 360f)
        };
        m_Bursts.Emit(burst, 1);
    }

    // What is left of the balloon, or the balloon that comes out of it, would hide the burst
    private Vector3 TowardsCamera(Vector3 position, float distance)
    {
        Vector3 offset = m_Camera.position - position;
        return position + Vector3.ClampMagnitude(offset, Mathf.Min(distance, offset.magnitude * 0.5f));
    }
}
