using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class KommandContext
{
    private readonly Dictionary<string, object> m_Arguments = new Dictionary<string, object>();
    private readonly KommandExecutor m_KommandExecutor;
    private readonly IKommandOutput m_Output;

    public KommandDefinitionSO Definition { get; }
    public string InvokedName { get; } // "teleport" if the player used the alias
    public string RawInput { get; }
    public GameObject Executor { get; } // may be null
    public Vector3 Origin { get; } // where @p measures from: the executor, or the camera if there is none
    public bool HasErrors { get; private set; }

    // Every command that can be executed, for commands like help
    public IEnumerable<KommandDefinitionSO> Definitions => m_KommandExecutor.Definitions;

    public KommandContext(KommandExecutor kommandExecutor, KommandDefinitionSO definition, string invokedName, string rawInput, GameObject executor, IKommandOutput output)
    {
        m_KommandExecutor = kommandExecutor;
        Definition = definition;
        InvokedName = invokedName;
        RawInput = rawInput;
        Executor = executor;
        Origin = GetOrigin(executor);
        m_Output = output;
    }

    private static Vector3 GetOrigin(GameObject executor)
    {
        if (executor != null) return executor.transform.position;

        Camera camera = Camera.main;
        return camera != null ? camera.transform.position : Vector3.zero;
    }

    internal void SetArgument(string parameterName, object value)
    {
        m_Arguments[parameterName] = value;
    }

    /// <summary>
    /// Returns a required argument, or an optional one with a default value. Throws if the name is wrong, the argument is missing or the type doesn't match.
    /// </summary>
    public T Get<T>(string parameterName)
    {
        if (!Definition.Parameters.Any(parameter => parameter.Name == parameterName))
        {
            string available = string.Join(", ", Definition.Parameters.Select(parameter => parameter.Name));
            throw new KommandException($"Command '{Definition.PrimaryName}' has no parameter '{parameterName}'. Available: {available}");
        }

        if (!m_Arguments.TryGetValue(parameterName, out object value))
            throw new KommandException($"Argument '{parameterName}' was not provided. Use TryGet for optional parameters without a default value.");

        if (value is not T typedValue)
            throw new KommandException($"Argument '{parameterName}' is {value.GetType().Name}, not {typeof(T).Name}.");

        return typedValue;
    }

    /// <summary>
    /// Returns an optional argument without throwing. False if it is missing or the type doesn't match.
    /// </summary>
    public bool TryGet<T>(string parameterName, out T value)
    {
        if (m_Arguments.TryGetValue(parameterName, out object rawValue) && rawValue is T typedValue)
        {
            value = typedValue;
            return true;
        }

        value = default;
        return false;
    }

    public bool TryGetDefinition(string name, out KommandDefinitionSO definition)
    {
        return m_KommandExecutor.TryGetDefinition(name, out definition);
    }

    /// <summary>
    /// Resolves a position relative to the executor. Writes an error and returns false if it uses ~ and there is no executor.
    /// </summary>
    public bool TryResolvePosition(KommandPosition position, out Vector3 result)
    {
        result = position.Resolve(Executor != null ? Executor.transform.position : Vector3.zero);

        if (!position.IsRelative || Executor != null) return true;

        Error("Relative coordinates need an executor.");
        return false;
    }

    public bool Has(string parameterName)
    {
        return m_Arguments.ContainsKey(parameterName);
    }

    public void Reply(string message)
    {
        m_Output?.WriteLine(message);
    }

    public void Error(string message)
    {
        HasErrors = true;
        m_Output?.WriteError(message);
    }

    public void ClearOutput()
    {
        m_Output?.Clear();
    }

    public void CloseOutput()
    {
        m_Output?.Close();
    }
}
