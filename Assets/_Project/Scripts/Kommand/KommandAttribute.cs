using System;
using UnityEngine.Scripting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class KommandAttribute : PreserveAttribute
{
    public string CommandId { get; }

    public KommandAttribute(string commandId)
    {
        CommandId = commandId;
    }
}
