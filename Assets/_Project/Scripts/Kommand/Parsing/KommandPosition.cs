using System.Globalization;
using UnityEngine;

// Coordinates as typed: absolute (10) or relative (~, ~5). The command chooses the point that ~ is relative to
public readonly struct KommandPosition
{
    private readonly Vector3 m_Values;
    private readonly bool m_IsRelativeX;
    private readonly bool m_IsRelativeY;
    private readonly bool m_IsRelativeZ;

    public KommandPosition(Vector3 values, bool isRelativeX, bool isRelativeY, bool isRelativeZ)
    {
        m_Values = values;
        m_IsRelativeX = isRelativeX;
        m_IsRelativeY = isRelativeY;
        m_IsRelativeZ = isRelativeZ;
    }

    public bool IsRelative => m_IsRelativeX || m_IsRelativeY || m_IsRelativeZ;

    public Vector3 Resolve(Vector3 origin)
    {
        return new Vector3(
            m_IsRelativeX ? origin.x + m_Values.x : m_Values.x,
            m_IsRelativeY ? origin.y + m_Values.y : m_Values.y,
            m_IsRelativeZ ? origin.z + m_Values.z : m_Values.z);
    }

    // "~ ~5 10", as it was typed
    public override string ToString()
    {
        return $"{FormatCoordinate(m_Values.x, m_IsRelativeX)} {FormatCoordinate(m_Values.y, m_IsRelativeY)} {FormatCoordinate(m_Values.z, m_IsRelativeZ)}";
    }

    private static string FormatCoordinate(float value, bool isRelative)
    {
        string number = value.ToString(CultureInfo.InvariantCulture);

        if (!isRelative) return number;

        return value == 0f ? "~" : $"~{number}";
    }
}
