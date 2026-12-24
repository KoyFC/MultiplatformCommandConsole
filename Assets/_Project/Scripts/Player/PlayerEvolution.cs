using System;
using UnityEngine;

[RequireComponent(typeof(PlayerLevel))]
public class PlayerEvolution : MonoBehaviour
{
    [Serializable]
    private struct Evolution
    {
        [Min(1)] public int Level;
        public GameObject Body;
        public bool HasEyelids;
    }

    [SerializeField] private Evolution[] m_Evolutions; // From lowest to highest level
    [SerializeField] private GameObject m_Eyelids;

    private PlayerLevel m_PlayerLevel;

    private void Awake()
    {
        m_PlayerLevel = GetComponent<PlayerLevel>();
    }

    private void OnEnable()
    {
        m_PlayerLevel.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        m_PlayerLevel.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        int current = Array.FindLastIndex(m_Evolutions, evolution => m_PlayerLevel.Level >= evolution.Level);

        for (int i = 0; i < m_Evolutions.Length; i++)
        {
            m_Evolutions[i].Body.SetActive(i == current);
        }

        m_Eyelids.SetActive(m_Evolutions[current].HasEyelids);
    }
}
