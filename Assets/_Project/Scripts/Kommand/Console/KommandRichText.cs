public static class KommandRichText
{
    // Shows tags typed by the player as plain text, so "echo <b>" can't break the following lines
    public static string Escape(string text)
    {
        return $"<noparse>{text?.Replace("</noparse>", "</noparse\u200B>")}</noparse>";
    }
}
