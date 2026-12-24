using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultScreen : MonoBehaviour
{
    private const string MENU_SCENE = "MainMenu";

    [SerializeField] private PlayerHealth m_PlayerHealth;
    [SerializeField] private PlayerLevel m_PlayerLevel;
    [SerializeField] private KommandConsole m_Console;
    [SerializeField] private KommandConsoleInputController m_ConsoleInput;

    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TMP_Text m_TitleText;
    [SerializeField] private TMP_Text m_DetailText;
    [SerializeField] private Button m_ContinueButton;
    [SerializeField] private Button m_RestartButton;
    [SerializeField] private Button m_MenuButton;
    [SerializeField] private Color m_VictoryColor;
    [SerializeField] private Color m_DefeatColor;

    private EnemySpawner m_Spawner;

    private void Awake()
    {
        m_Panel.SetActive(false);
        m_ContinueButton.onClick.AddListener(Continue);
        m_RestartButton.onClick.AddListener(Restart);
        m_MenuButton.onClick.AddListener(OpenMenu);
    }

    private void Start()
    {
        m_Spawner = EnemySpawner.Instance;
        m_Spawner.OnRoundsCompleted += ShowVictory;
        m_PlayerHealth.OnDied += ShowDefeat;
    }

    private void OnDestroy()
    {
        if (m_Spawner != null) m_Spawner.OnRoundsCompleted -= ShowVictory;
        if (m_PlayerHealth != null) m_PlayerHealth.OnDied -= ShowDefeat;
    }

    private void ShowVictory()
    {
        Show("VICTORY", m_VictoryColor, true);
    }

    private void ShowDefeat()
    {
        Show("DEFEAT", m_DefeatColor, false);
    }

    private void Show(string title, Color color, bool canContinue)
    {
        if (m_Panel.activeSelf) return;

        // Before closing the console, or the game would run between the two pauses
        GamePause.Instance.SetGameOver(true);
        m_Console.SetOpen(false);
        m_ConsoleInput.enabled = false;

        m_TitleText.text = title;
        m_TitleText.color = color;
        m_DetailText.text = $"ROUND {m_Spawner.Round}  -  LEVEL {m_PlayerLevel.Level}";
        m_ContinueButton.gameObject.SetActive(canContinue);
        m_Panel.SetActive(true);
        StartCoroutine(SelectButton(canContinue ? m_ContinueButton : m_RestartButton));
    }

    // One frame later, or the Enter that submitted a command like "hp 0" would also press the button
    private IEnumerator SelectButton(Button button)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private void Continue()
    {
        m_Panel.SetActive(false);
        m_ConsoleInput.enabled = true;
        GamePause.Instance.SetGameOver(false);
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OpenMenu()
    {
        SceneManager.LoadScene(MENU_SCENE);
    }
}
