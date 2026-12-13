using UnityEngine;
using UnityEngine.InputSystem;

public sealed class KommandConsoleInputController : KommandConsoleModule
{
    [SerializeField] private Key m_OpenKey = Key.T;
    [SerializeField] private Key m_CloseKey = Key.Escape;

    public override string OptionalNote => "Remove or disable it to open and close the console with your own input.";

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (!Console.IsOpen && keyboard[m_OpenKey].wasPressedThisFrame)
            Console.SetOpen(true);
        else if (Console.IsOpen && keyboard[m_CloseKey].wasPressedThisFrame)
            Console.SetOpen(false);
    }
}
