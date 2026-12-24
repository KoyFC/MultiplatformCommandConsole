using UnityEngine;

public class PlayerDoomAtmosphere : MonoBehaviour
{
    [SerializeField] private Material m_DoomSkybox;
    [SerializeField] private Color m_DoomFogColor;
    [SerializeField] private Color m_DoomAmbientColor;
    [SerializeField] private Color m_DoomSunColor;

    private PlayerDoomMode m_PlayerDoomMode;
    private Light m_Sun;
    private Material m_NormalSkybox;
    private Color m_NormalFogColor;
    private Color m_NormalAmbientColor;
    private Color m_NormalSunColor;

    private void Awake()
    {
        m_PlayerDoomMode = GetComponentInParent<PlayerDoomMode>();
        m_Sun = RenderSettings.sun;
        m_NormalSkybox = RenderSettings.skybox;
        m_NormalFogColor = RenderSettings.fogColor;
        m_NormalAmbientColor = RenderSettings.ambientLight;
        if (m_Sun != null) m_NormalSunColor = m_Sun.color;
    }

    private void OnEnable()
    {
        m_PlayerDoomMode.OnActiveChanged += OnDoomModeChanged;
    }

    private void OnDisable()
    {
        m_PlayerDoomMode.OnActiveChanged -= OnDoomModeChanged;
    }

    private void OnDoomModeChanged(bool active)
    {
        RenderSettings.skybox = active ? m_DoomSkybox : m_NormalSkybox;
        RenderSettings.fogColor = active ? m_DoomFogColor : m_NormalFogColor;
        RenderSettings.ambientLight = active ? m_DoomAmbientColor : m_NormalAmbientColor;

        // Already destroyed when the scene closes in doom mode
        if (m_Sun != null) m_Sun.color = active ? m_DoomSunColor : m_NormalSunColor;
    }
}
