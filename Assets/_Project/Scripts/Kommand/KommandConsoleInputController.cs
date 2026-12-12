using UnityEngine;
using UnityEngine.InputSystem;

// Optional: remove it to open and close the console with your own input
[RequireComponent(typeof(KommandConsole))]
public sealed class KommandConsoleInputController : MonoBehaviour
{
    [SerializeField] private Key m_OpenKey = Key.T;
    [SerializeField] private Key m_CloseKey = Key.Escape;

    private KommandConsole m_KommandConsole;

    private void Awake()
    {
        m_KommandConsole = GetComponent<KommandConsole>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (!m_KommandConsole.IsOpen && keyboard[m_OpenKey].wasPressedThisFrame)
            m_KommandConsole.SetOpen(true);
        else if (m_KommandConsole.IsOpen && keyboard[m_CloseKey].wasPressedThisFrame)
            m_KommandConsole.SetOpen(false);
    }
}
