using UnityEngine;

public enum BalloonReaction { None, Sweat, Blush }

// Sweat or blush on the balloons around the aura, all drawn by two shared particle systems
[DefaultExecutionOrder(200)] // After the camera has moved
public class BalloonReactions : Singleton<BalloonReactions>
{
    private const float MAX_RADIUS = 1.2f; // The blimps would get huge drops and cheeks
    private const float SWEAT_INTERVAL = 1.2f;
    private const float BLUSH_SIZE = 0.65f;
    private const float BLUSH_SPACING = 0.5f;

    [SerializeField] private PlayerAura m_PlayerAura;
    [SerializeField] private ParticleSystem m_Sweat;
    [SerializeField] private ParticleSystem m_Blush;

    private Transform m_Camera;
    private ParticleSystem.Particle[] m_Cheeks = new ParticleSystem.Particle[64];
    private int m_CheekCount;
    private ParticleSystem.Particle[] m_Drops;
    private bool m_IsReacting;

    private void LateUpdate()
    {
        if (!m_PlayerAura.IsActive)
        {
            if (m_IsReacting) Calm();
            return;
        }

        m_IsReacting = true;
        if (m_Camera == null) m_Camera = Camera.main.transform;

        Vector3 player = m_PlayerAura.transform.position;
        float radius = m_PlayerAura.ReactionRadius;
        m_CheekCount = 0;

        foreach (Balloon balloon in Balloon.Active)
        {
            Bounds body = balloon.BodyBounds;
            Vector3 offset = body.ClosestPoint(player) - player;
            offset.y = 0f;

            if (balloon.Reaction == BalloonReaction.None)
            {
                if (offset.sqrMagnitude > radius * radius) continue;
                balloon.Reaction = Random.value < 0.5f ? BalloonReaction.Sweat : BalloonReaction.Blush;
                balloon.NextSweatTime = Time.time + Random.Range(0f, SWEAT_INTERVAL); // Not all at once
            }

            if (balloon.Reaction == BalloonReaction.Sweat) Sweat(balloon, body);
            else if (balloon.Cheek != null) BlushFace(balloon);
            else Blush(balloon, body);
        }

        m_Blush.SetParticles(m_Cheeks, m_CheekCount);
        TurnDrops();
    }

    private void Calm()
    {
        m_IsReacting = false;
        foreach (Balloon balloon in Balloon.Active)
        {
            balloon.Reaction = BalloonReaction.None;
        }

        m_Sweat.Clear();
        m_Blush.Clear();
    }

    // Drops that jump off the top, to one side or the other
    private void Sweat(Balloon balloon, Bounds body)
    {
        if (Time.time < balloon.NextSweatTime) return;
        balloon.NextSweatTime = Time.time + SWEAT_INTERVAL * Random.Range(0.8f, 1.4f);

        float size = GetRadius(body);
        float side = Random.value < 0.5f ? -1f : 1f;
        Vector3 toCamera = (m_Camera.position - body.center).normalized;
        Vector3 position = body.center + Vector3.up * (body.extents.y * 0.7f) + (m_Camera.right * (side * 0.7f) + toCamera * 0.7f) * size;

        ParticleSystem.EmitParams drop = new ParticleSystem.EmitParams
        {
            position = position,
            velocity = (m_Camera.right * (side * 1.2f) + Vector3.up * 1.8f) * size,
            startSize = size * 0.55f
        };
        m_Sweat.Emit(drop, 1);
    }

    // The tip trails behind, so the drops turn along their arc
    private void TurnDrops()
    {
        m_Drops ??= new ParticleSystem.Particle[m_Sweat.main.maxParticles];
        int count = m_Sweat.GetParticles(m_Drops);
        for (int i = 0; i < count; i++)
        {
            Vector3 velocity = m_Camera.InverseTransformDirection(m_Drops[i].totalVelocity);
            m_Drops[i].rotation = Mathf.Atan2(-velocity.x, -velocity.y) * Mathf.Rad2Deg;
        }

        m_Sweat.SetParticles(m_Drops, count);
    }

    // Two cheeks on the side the camera sees
    private void Blush(Balloon balloon, Bounds body)
    {
        float size = GetRadius(body);
        Vector3 eye = m_Camera.position;

        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 target = body.center + m_Camera.right * (side * size * BLUSH_SPACING);
            Vector3 toTarget = target - eye;
            float distance = toTarget.magnitude;
            Vector3 direction = toTarget / distance;
            if (balloon.Collider.Raycast(new Ray(eye, direction), out RaycastHit hit, distance)) distance = hit.distance;

            AddCheek(eye + direction * Mathf.Max(distance - size * 0.45f, 0.3f), m_Camera.rotation, size * BLUSH_SIZE);
        }
    }

    // Flat on the cheeks, the body of a blimp is much longer than its face
    private void BlushFace(Balloon balloon)
    {
        Transform cheek = balloon.Cheek;
        Transform face = cheek.parent;
        float size = cheek.lossyScale.x;

        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 mirror = new Vector3(side, 1f, 1f);
            Vector3 normal = face.TransformDirection(Vector3.Scale(cheek.localRotation * Vector3.forward, mirror));
            Vector3 position = face.TransformPoint(Vector3.Scale(cheek.localPosition, mirror));
            AddCheek(position, Quaternion.LookRotation(-normal, face.up), size);
        }
    }

    private void AddCheek(Vector3 position, Quaternion rotation, float size)
    {
        if (m_CheekCount == m_Cheeks.Length) System.Array.Resize(ref m_Cheeks, m_CheekCount * 2);
        m_Cheeks[m_CheekCount++] = new ParticleSystem.Particle
        {
            position = position,
            rotation3D = -rotation.eulerAngles, // The particles turn the other way
            startSize = size,
            startColor = Color.white,
            startLifetime = 1f,
            remainingLifetime = 1f
        };
    }

    private static float GetRadius(Bounds body)
    {
        return Mathf.Min((body.extents.x + body.extents.y + body.extents.z) / 3f, MAX_RADIUS);
    }
}
