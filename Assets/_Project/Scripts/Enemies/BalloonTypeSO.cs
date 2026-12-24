using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Balloon", menuName = "Enemies/Balloon Type")]
public class BalloonTypeSO : ScriptableObject
{
    [Serializable]
    public struct Child
    {
        public BalloonTypeSO Type;
        [Min(1)] public int Count;
    }

    [SerializeField] private Balloon m_Prefab;
    [SerializeField] private Color m_Color = Color.white; // Multiplies the texture of the prefab
    [SerializeField, Min(1)] private int m_Health = 1;
    [SerializeField, Min(0f)] private float m_Speed = 1.5f;
    [SerializeField, Min(0)] private int m_Damage = 5;
    [SerializeField, Min(0f)] private float m_JumpDistance = 6f;
    [Tooltip("What comes out when it pops. If empty, it is gone and can drop ammo.")]
    [SerializeField] private Child[] m_Children;

    public Balloon Prefab => m_Prefab;
    public Color Color => m_Color;
    public int Health => m_Health;
    public bool IsBlimp => m_Health > 1;
    public float Speed => m_Speed;
    public int Damage => m_Damage;
    public float JumpDistance => m_JumpDistance;
    public IReadOnlyList<Child> Children => m_Children;

    public Balloon Spawn(Vector3 position)
    {
        Balloon balloon = PrefabPool.Get(m_Prefab, position, Quaternion.identity);
        balloon.SetType(this);
        return balloon;
    }
}
