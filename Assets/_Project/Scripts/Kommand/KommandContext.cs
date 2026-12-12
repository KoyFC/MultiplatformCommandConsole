using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class KommandContext
{
    private readonly Dictionary<string, object> m_Arguments = new Dictionary<string, object>();
    private readonly Action<string> m_Reply;
    private readonly Action<string> m_Error;

    public KommandDefinitionSO Definition { get; }
    public string InvokedName { get; } // "teleport" if the player used the alias
    public string RawInput { get; }
    public GameObject Executor { get; } // may be null
    public bool HasErrors { get; private set; }

    public KommandContext(KommandDefinitionSO definition, string invokedName, string rawInput, GameObject executor, Action<string> reply, Action<string> error)
    {
        Definition = definition;
        InvokedName = invokedName;
        RawInput = rawInput;
        Executor = executor;
        m_Reply = reply;
        m_Error = error;
    }

    internal void SetArgument(string parameterName, object value)
    {
        m_Arguments[parameterName] = value;
    }

    /// <summary>
    /// Returns a required argument. Throws if the name is wrong, the argument is missing or the type doesn't match.
    /// </summary>
    public T Get<T>(string parameterName)
    {
        if (!Definition.Parameters.Any(parameter => parameter.Name == parameterName))
        {
            string available = string.Join(", ", Definition.Parameters.Select(parameter => parameter.Name));
            throw new KommandException($"Command '{Definition.PrimaryName}' has no parameter '{parameterName}'. Available: {available}");
        }

        if (!m_Arguments.TryGetValue(parameterName, out object value))
            throw new KommandException($"Argument '{parameterName}' was not provided. Use TryGet for optional parameters.");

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

    public bool Has(string parameterName)
    {
        return m_Arguments.ContainsKey(parameterName);
    }

    public void Reply(string message)
    {
        m_Reply?.Invoke(message);
    }

    public void Error(string message)
    {
        HasErrors = true;
        m_Error?.Invoke(message);
    }
}
