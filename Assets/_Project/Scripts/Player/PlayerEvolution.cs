using System;
using UnityEngine;

[RequireComponent(typeof(PlayerLevel), typeof(PlayerAura))]
public class PlayerEvolution : MonoBehaviour
{
    [Serializable]
    private struct Evolution
    {
        [Min(1)] public int Level;
        public GameObject Body;
        public bool HasEyelids;
        public bool HasCape;
    }

    [SerializeField] private Evolution[] m_Evolutions; // From lowest to highest level
    [SerializeField] private GameObject m_Eyelids;
    [SerializeField] private GameObject m_Cape;

    private PlayerLevel m_PlayerLevel;
    private PlayerAura m_PlayerAura;

    private void Awake()
    {
        m_PlayerLevel = GetComponent<PlayerLevel>();
        m_PlayerAura = GetComponent<PlayerAura>();
    }

    private void OnEnable()
    {
        m_PlayerLevel.OnChanged += Refresh;
        m_PlayerAura.OnActiveChanged += OnAuraChanged;
        Refresh();
    }

    private void OnDisable()
    {
        m_PlayerLevel.OnChanged -= Refresh;
        m_PlayerAura.OnActiveChanged -= OnAuraChanged;
    }

    private void OnAuraChanged(bool active)
    {
        Refresh();
    }

    private void Refresh()
    {
        int current = Array.FindLastIndex(m_Evolutions, evolution => m_PlayerLevel.Level >= evolution.Level);

        for (int i = 0; i < m_Evolutions.Length; i++)
        {
            m_Evolutions[i].Body.SetActive(i == current);
        }

        m_Eyelids.SetActive(m_Evolutions[current].HasEyelids);
        // The aura brings its own cape
        m_Cape.SetActive(m_Evolutions[current].HasCape && !m_PlayerAura.IsActive);
    }
}
