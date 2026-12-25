using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Waves the bone chains of the cape, more toward the hem
public class CapeWind : MonoBehaviour
{
    private struct Link
    {
        public Transform Bone;
        public Quaternion Rest;
        public int Depth;
        public float Offset;
    }

    [SerializeField, Min(0f)] private float m_Speed = 5f;
    [Tooltip("Degrees the hem is blown back.")]
    [SerializeField] private float m_Lift = 28f;
    [Tooltip("Degrees of the wave, per bone at the hem.")]
    [SerializeField] private float m_Flutter = 6f;
    [SerializeField] private float m_Sway = 2f;
    [Tooltip("Delay from one bone to the next one down.")]
    [SerializeField] private float m_Phase = 1.1f;

    private readonly List<Link> m_Links = new List<Link>();

    private void Awake()
    {
        // Parents come before their children, so each one turns on top of the previous
        foreach (Transform bone in GetComponentsInChildren<Transform>(true))
        {
            Match match = Regex.Match(bone.name, @"^cape (left|right|middle) (\d)([a-e])$");
            if (!match.Success) continue;

            float side = match.Groups[1].Value == "left" ? 1f : match.Groups[1].Value == "right" ? -1f : 0f;
            m_Links.Add(new Link
            {
                Bone = bone,
                Rest = bone.localRotation,
                Depth = match.Groups[3].Value[0] - 'a' + 1,
                Offset = side * int.Parse(match.Groups[2].Value) * 0.7f
            });
        }
    }

    private void LateUpdate()
    {
        foreach (Link link in m_Links)
        {
            link.Bone.localRotation = link.Rest;
        }

        Transform player = transform.root;
        foreach (Link link in m_Links)
        {
            float wave = Time.time * m_Speed - link.Depth * m_Phase + link.Offset;
            float strength = link.Depth / 5f;
            // The first bone carries the lift, the rest follow it
            float lift = link.Depth == 1 ? m_Lift : 0f;
            float pitch = lift * (1f + 0.3f * Mathf.Sin(Time.time * m_Speed * 0.4f)) + Mathf.Sin(wave) * m_Flutter * strength;
            float roll = Mathf.Sin(wave * 0.6f) * m_Sway * strength;

            link.Bone.rotation = Quaternion.AngleAxis(pitch, player.right) * Quaternion.AngleAxis(roll, player.forward) * link.Bone.rotation;
        }
    }
}
