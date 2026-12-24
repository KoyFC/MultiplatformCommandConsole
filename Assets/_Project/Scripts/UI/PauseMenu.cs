using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    private const string MENU_SCENE = "MainMenu";

    [SerializeField] private InputActionReference m_PauseActionReference;
    [SerializeField] private KommandConsoleInputController m_ConsoleInput;

    [SerializeField] private GameObject m_Panel;
    [SerializeField] private Button m_ContinueButton;
    [SerializeField] private Button m_RestartButton;
    [SerializeField] private Button m_MenuButton;
    [SerializeField] private Button m_PauseButton; // On screen, for touch and mouse

    private void Awake()
    {
        m_Panel.SetActive(false);
        m_ContinueButton.onClick.AddListener(Close);
        m_RestartButton.onClick.AddListener(Restart);
        m_MenuButton.onClick.AddListener(OpenMenu);
        m_PauseButton.onClick.AddListener(Open);
    }

    // A callback and not Update, so the console is still open when Escape is about to close it
    private void OnEnable()
    {
        m_PauseActionReference.action.performed += OnPausePerformed;
        m_PauseActionReference.action.Enable();
        GamePause.OnPausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        m_PauseActionReference.action.performed -= OnPausePerformed;
        m_PauseActionReference.action.Disable();
        GamePause.OnPausedChanged -= OnPausedChanged;
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (GamePause.IsMenuOpen) Close();
        else Open();
    }

    private void Open()
    {
        if (GamePause.IsPaused) return;

        m_ConsoleInput.enabled = false;
        m_Panel.SetActive(true);
        GamePause.Instance.SetMenuOpen(true);
        EventSystem.current.SetSelectedGameObject(m_ContinueButton.gameObject);
    }

    private void Close()
    {
        m_Panel.SetActive(false);
        m_ConsoleInput.enabled = true;
        GamePause.Instance.SetMenuOpen(false);
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OpenMenu()
    {
        SceneManager.LoadScene(MENU_SCENE);
    }

    private void OnPausedChanged()
    {
        m_PauseButton.gameObject.SetActive(!GamePause.IsPaused);
    }
}
