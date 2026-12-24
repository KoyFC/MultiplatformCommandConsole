using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private const string GAME_SCENE = "SampleScene";

    [SerializeField] private Button m_RoundsButton;
    [SerializeField] private Button m_InfiniteButton;
    [SerializeField] private Button m_QuitButton;

    private void Awake()
    {
        m_RoundsButton.onClick.AddListener(PlayRounds);
        m_InfiniteButton.onClick.AddListener(PlayInfinite);
        m_QuitButton.onClick.AddListener(Quit);
    }

    private void PlayRounds()
    {
        Play(SpawnMode.Rounds);
    }

    private void PlayInfinite()
    {
        Play(SpawnMode.Infinite);
    }

    private void Play(SpawnMode mode)
    {
        EnemySpawner.SelectMode(mode);
        SceneManager.LoadScene(GAME_SCENE);
    }

    private void Quit()
    {
        Application.Quit();
    }
}
