using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Combines the props into a few meshes. The ones that are close together go to different groups,
// each with its own stencil number, or their outlines would not be drawn over each other.
// Only for doom and aura mode, the top down camera sees so few props that drawing them one by one is cheaper
public class MapBatcher : MonoBehaviour
{
    private static readonly int STENCIL_REF = Shader.PropertyToID("_StencilRef");
    private static readonly int STENCIL_FAIL = Shader.PropertyToID("_StencilFail");
    private const int FIRST_STENCIL_REF = 16; // The rest of the models use the lower ones
    private const int CASTER_GROUPS = 8;
    private const int DETAIL_GROUPS = 2; // The flowers and the grass, without shadow
    private const int GROUPS = CASTER_GROUPS + DETAIL_GROUPS;

    [SerializeField] private Material m_Material;
    [SerializeField] private PlayerDoomMode m_PlayerDoomMode;

    private PlayerAura m_PlayerAura;
    private readonly List<MeshRenderer> m_Props = new List<MeshRenderer>();
    private readonly List<MeshRenderer> m_Batches = new List<MeshRenderer>();
    private readonly List<Object> m_Created = new List<Object>();

    private void Awake()
    {
        m_PlayerAura = m_PlayerDoomMode.GetComponent<PlayerAura>();

        List<Vector3>[] positions = new List<Vector3>[GROUPS];
        Material[] materials = new Material[GROUPS];
        for (int i = 0; i < GROUPS; i++)
        {
            positions[i] = new List<Vector3>();
            materials[i] = new Material(m_Material);
            materials[i].SetFloat(STENCIL_REF, FIRST_STENCIL_REF + i);
            // Keeps the mark, the props of a group share a single outline draw
            materials[i].SetFloat(STENCIL_FAIL, (float)StencilOp.Keep);
            m_Created.Add(materials[i]);
        }

        Dictionary<(int group, int quadrant), List<CombineInstance>> batches = new Dictionary<(int group, int quadrant), List<CombineInstance>>();
        foreach (MeshRenderer prop in GetComponentsInChildren<MeshRenderer>())
        {
            if (prop.sharedMaterial != m_Material) continue;

            Vector3 position = transform.InverseTransformPoint(prop.transform.position);
            int group = GetFarthestGroup(positions, position, prop.shadowCastingMode != ShadowCastingMode.Off);
            positions[group].Add(position);

            // By quadrants, so the camera still skips what is behind it
            (int, int) key = (group, (position.x < 0f ? 0 : 1) + (position.z < 0f ? 0 : 2));
            if (!batches.TryGetValue(key, out List<CombineInstance> parts))
            {
                parts = new List<CombineInstance>();
                batches.Add(key, parts);
            }

            parts.Add(new CombineInstance
            {
                mesh = prop.GetComponent<MeshFilter>().sharedMesh,
                transform = transform.worldToLocalMatrix * prop.transform.localToWorldMatrix
            });
            m_Props.Add(prop);
        }

        foreach (KeyValuePair<(int group, int quadrant), List<CombineInstance>> batch in batches)
        {
            CreateBatch(batch.Value, materials[batch.Key.group], batch.Key.group < CASTER_GROUPS);
        }
    }

    private void OnEnable()
    {
        m_PlayerDoomMode.OnActiveChanged += OnModeChanged;
        m_PlayerAura.OnActiveChanged += OnModeChanged;
        OnModeChanged(true);
    }

    private void OnDisable()
    {
        m_PlayerDoomMode.OnActiveChanged -= OnModeChanged;
        m_PlayerAura.OnActiveChanged -= OnModeChanged;
    }

    private void OnDestroy()
    {
        foreach (Object created in m_Created)
        {
            Destroy(created);
        }
    }

    private void OnModeChanged(bool active)
    {
        ShowBatches(m_PlayerDoomMode.IsActive || m_PlayerAura.IsActive);
    }

    private void ShowBatches(bool show)
    {
        foreach (MeshRenderer batch in m_Batches)
        {
            batch.enabled = show;
        }

        foreach (MeshRenderer prop in m_Props)
        {
            prop.enabled = !show;
        }
    }

    // The group whose closest prop is the farthest away
    private int GetFarthestGroup(List<Vector3>[] positions, Vector3 position, bool castsShadow)
    {
        int first = castsShadow ? 0 : CASTER_GROUPS;
        int end = castsShadow ? CASTER_GROUPS : GROUPS;
        int farthest = first;
        float farthestDistance = -1f;
        for (int i = first; i < end; i++)
        {
            float closest = float.MaxValue;
            foreach (Vector3 other in positions[i])
            {
                closest = Mathf.Min(closest, (other - position).sqrMagnitude);
            }

            if (closest <= farthestDistance) continue;
            farthest = i;
            farthestDistance = closest;
        }

        return farthest;
    }

    private void CreateBatch(List<CombineInstance> parts, Material material, bool castsShadow)
    {
        Mesh mesh = new Mesh();
        mesh.CombineMeshes(parts.ToArray());
        mesh.UploadMeshData(true);
        m_Created.Add(mesh);

        GameObject batch = new GameObject("Batch", typeof(MeshFilter), typeof(MeshRenderer));
        batch.transform.SetParent(transform, false);
        batch.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer batchRenderer = batch.GetComponent<MeshRenderer>();
        batchRenderer.sharedMaterial = material;
        batchRenderer.shadowCastingMode = castsShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
        m_Batches.Add(batchRenderer);
    }
}
