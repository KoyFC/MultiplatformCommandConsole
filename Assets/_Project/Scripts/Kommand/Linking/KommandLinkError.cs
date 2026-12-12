using System.Reflection;

public readonly struct KommandLinkError
{
    public string Message { get; }
    public MethodInfo Method { get; }

    public KommandLinkError(string message, MethodInfo method)
    {
        Message = message;
        Method = method;
    }
}
