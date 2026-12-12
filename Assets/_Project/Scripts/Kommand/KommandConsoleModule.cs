using UnityEngine;

// Optional part of the console: removing or disabling it only turns its feature off
// Uses a custom editor to show a note in the inspector, so the user knows what it does and that it can be removed
[RequireComponent(typeof(KommandConsole))]
public abstract class KommandConsoleModule : MonoBehaviour
{
    protected KommandConsole Console { get; private set; }

    // Shown in the inspector
    public abstract string OptionalNote { get; }

    protected virtual void Awake()
    {
        Console = GetComponent<KommandConsole>();
    }
}
