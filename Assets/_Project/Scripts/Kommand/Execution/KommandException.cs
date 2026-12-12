using System;

public sealed class KommandException : Exception
{
    public KommandException(string message) : base(message)
    {
    }
}
