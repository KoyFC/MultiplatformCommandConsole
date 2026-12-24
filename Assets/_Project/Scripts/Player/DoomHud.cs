using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DoomHud : MonoBehaviour
{
    private const float PAUSED_ALPHA = 0.35f;
    private const float FLASH_TIME = 0.04f;
    private const float FIRING_FACE_TIME = 0.4f;
    private const float PARRIED_FACE_TIME = 0.4f;
    private const float HURT_FACE_TIME = 0.5f;
    private const float RECOIL = 4f;
    private const float HURT_RECOIL = 14f;
    private const float RECOIL_RECOVERY = 50f; // Units per second
    private const float BOB_WIDTH = 4f;
    private const float BOB_HEIGHT = 2.5f;
    private const float BOB_FREQUENCY = 7f;
    private const float GLANCE_STEP_TIME = 0.45f;

    [SerializeField] private PlayerAmmo m_PlayerAmmo;
    [SerializeField] private PlayerHealth m_PlayerHealth;
    [SerializeField] private PlayerGun m_PlayerGun;
    [SerializeField] private PlayerFists m_PlayerFists;
    [SerializeField] private PlayerParry m_PlayerParry;
    [SerializeField] private CharacterController m_CharacterController;
    [SerializeField] private PlayerHurtEffect m_PlayerHurtEffect;

    [SerializeField] private CanvasGroup m_CanvasGroup;
    [SerializeField] private CanvasGroup m_HandsGroup;
    [SerializeField] private TMP_Text m_AmmoText;
    [SerializeField] private TMP_Text m_HealthText;
    [SerializeField] private Image m_WeaponImage;
    [SerializeField] private Sprite[] m_WeaponFrames;
    [SerializeField] private RectTransform m_MuzzleFlash; // Behind the weapon, so it peeks out of the barrels
    [SerializeField] private RectTransform m_Fists;
    [SerializeField] private Image m_FaceImage;
    [SerializeField] private Sprite[] m_FaceFrames; // The first one is the resting face
    [SerializeField] private Vector2 m_GlanceInterval = new(2.5f, 5.5f);
    [SerializeField] private Sprite m_FiringFace;
    [SerializeField] private Sprite m_ParriedFace;
    [SerializeField] private Sprite m_HurtFace;

    private Vector2 m_WeaponPosition;
    private Vector2 m_FlashPosition;
    private Vector2 m_FistsPosition;
    private int m_WeaponFrame;
    private float m_Recoil;
    private float m_BobTime;
    private float m_FlashEndTime;
    private float m_FaceTime; // Ignores the time scale, but stops with the pause
    private float m_FiringEndTime;
    private float m_ParriedEndTime;
    private float m_HurtEndTime;
    private float m_NextGlanceTime;
    private int m_LookSteps;

    private void Awake()
    {
        m_WeaponPosition = m_WeaponImage.rectTransform.anchoredPosition;
        m_FlashPosition = m_MuzzleFlash.anchoredPosition;
        m_FistsPosition = m_Fists.anchoredPosition;
    }

    private void OnEnable()
    {
        m_PlayerAmmo.OnAmmoChanged += RefreshAmmo;
        m_PlayerHealth.OnHealthChanged += RefreshHealth;
        m_PlayerGun.OnShot += OnShot;
        m_PlayerFists.OnPunch += OnPunch;
        m_PlayerFists.OnSelectionChanged += RefreshWeapon;
        m_PlayerParry.OnParried += OnParried;
        m_PlayerHealth.OnDamaged += OnDamaged;

        // Ammo and health can change while the HUD is off
        RefreshAmmo();
        RefreshHealth();
        m_Recoil = 0f;
        m_FlashEndTime = 0f;
        m_FiringEndTime = 0f;
        m_ParriedEndTime = 0f;
        m_HurtEndTime = 0f;
        ScheduleGlance();
        RefreshWeapon();
        m_MuzzleFlash.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        m_PlayerAmmo.OnAmmoChanged -= RefreshAmmo;
        m_PlayerHealth.OnHealthChanged -= RefreshHealth;
        m_PlayerGun.OnShot -= OnShot;
        m_PlayerFists.OnPunch -= OnPunch;
        m_PlayerFists.OnSelectionChanged -= RefreshWeapon;
        m_PlayerParry.OnParried -= OnParried;
        m_PlayerHealth.OnDamaged -= OnDamaged;
    }

    private void Update()
    {
        m_CanvasGroup.alpha = GamePause.IsPaused ? PAUSED_ALPHA : 1f;
        m_HandsGroup.alpha = m_PlayerHurtEffect.Alpha;
        m_MuzzleFlash.gameObject.SetActive(Time.time < m_FlashEndTime);
        MoveWeapon();
        UpdateFace();
    }

    private void RefreshAmmo()
    {
        m_AmmoText.text = m_PlayerAmmo.Ammo.ToString();
    }

    private void RefreshHealth()
    {
        m_HealthText.text = $"{Mathf.CeilToInt(100f * m_PlayerHealth.Health / m_PlayerHealth.MaxHealth)}%";
    }

    private void RefreshWeapon()
    {
        m_WeaponImage.gameObject.SetActive(!m_PlayerFists.IsSelected);
        m_Fists.gameObject.SetActive(m_PlayerFists.IsSelected);
        m_FlashEndTime = 0f;
    }

    private void OnPunch(bool isRightHand, bool isWave)
    {
        m_FiringEndTime = m_FaceTime + FIRING_FACE_TIME;
    }

    private void OnParried()
    {
        m_ParriedEndTime = m_FaceTime + PARRIED_FACE_TIME;
    }

    private void OnDamaged()
    {
        m_Recoil = HURT_RECOIL;
        m_HurtEndTime = m_FaceTime + HURT_FACE_TIME;
    }

    private void OnShot()
    {
        m_WeaponFrame = (m_WeaponFrame + 1) % m_WeaponFrames.Length;
        m_WeaponImage.sprite = m_WeaponFrames[m_WeaponFrame];
        m_Recoil = Mathf.Max(m_Recoil, RECOIL);
        // Every other shot, a flash on all of them is tiring to look at
        if (m_WeaponFrame == 0) m_FlashEndTime = Time.time + FLASH_TIME;
        m_FiringEndTime = m_FaceTime + FIRING_FACE_TIME;
    }

    // Only moves down from the start position, so the cut off arms never show
    private void MoveWeapon()
    {
        Vector3 velocity = m_CharacterController.velocity;
        velocity.y = 0f;

        Vector2 offset = Vector2.zero;
        if (velocity.sqrMagnitude > 0.1f)
        {
            m_BobTime += Time.deltaTime * BOB_FREQUENCY;
            offset = new Vector2(Mathf.Sin(m_BobTime) * BOB_WIDTH, -Mathf.Abs(Mathf.Cos(m_BobTime)) * BOB_HEIGHT);
        }

        m_Recoil = Mathf.MoveTowards(m_Recoil, 0f, RECOIL_RECOVERY * Time.deltaTime);
        offset.y -= m_Recoil;
        m_WeaponImage.rectTransform.anchoredPosition = m_WeaponPosition + offset;
        m_MuzzleFlash.anchoredPosition = m_FlashPosition + offset;
        m_Fists.anchoredPosition = m_FistsPosition + offset;
    }

    private void UpdateFace()
    {
        if (!GamePause.IsPaused) m_FaceTime += Time.unscaledDeltaTime;

        bool hasParried = m_FaceTime < m_ParriedEndTime;
        bool isHurt = m_FaceTime < m_HurtEndTime;
        if (hasParried || isHurt || m_FaceTime < m_FiringEndTime)
        {
            m_FaceImage.sprite = hasParried ? m_ParriedFace : isHurt ? m_HurtFace : m_FiringFace;
            ScheduleGlance();
            return;
        }

        // Negative until the glance starts
        int step = Mathf.FloorToInt((m_FaceTime - m_NextGlanceTime) / GLANCE_STEP_TIME);
        if (step > m_LookSteps) ScheduleGlance();

        m_FaceImage.sprite = m_FaceFrames[GetFaceFrame(step)];
    }

    // Looks from side to side raising an eyebrow, then gets angry. No in-between frames, so it snaps
    private int GetFaceFrame(int step)
    {
        if (step < 0 || step > m_LookSteps) return 0;

        return step == m_LookSteps ? 3 : 1 + step % 2;
    }

    private void ScheduleGlance()
    {
        m_NextGlanceTime = m_FaceTime + Random.Range(m_GlanceInterval.x, m_GlanceInterval.y);
        m_LookSteps = 2 * Random.Range(1, 4);
    }
}
