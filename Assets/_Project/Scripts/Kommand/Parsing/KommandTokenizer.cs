using System.Collections.Generic;
using System.Text;

public static class KommandTokenizer
{
    // "quoted text" and @e[tag=Enemy, name=Zombie] are single tokens.
    public static bool TryTokenize(string input, out Queue<string> tokens, out string errorMessage)
    {
        tokens = new Queue<string>();
        errorMessage = null;

        StringBuilder currentToken = new StringBuilder();
        bool hasToken = false;
        bool isInsideQuotes = false;
        int openQuoteIndex = 0;
        int bracketDepth = 0;
        int openBracketIndex = 0;

        for (int index = 0; index < input.Length; index++)
        {
            char character = input[index];

            if (isInsideQuotes)
            {
                if (character == '\\' && index + 1 < input.Length && input[index + 1] == '"')
                    currentToken.Append(input[++index]);
                else if (character == '"')
                    isInsideQuotes = false;
                else
                    currentToken.Append(character);
                continue;
            }

            if (char.IsWhiteSpace(character) && bracketDepth == 0)
            {
                if (hasToken)
                {
                    tokens.Enqueue(currentToken.ToString());
                    currentToken.Clear();
                    hasToken = false;
                }
                continue;
            }

            hasToken = true;

            if (character == '"')
            {
                isInsideQuotes = true;
                openQuoteIndex = index;
                continue;
            }

            if (character == '[' && bracketDepth++ == 0)
                openBracketIndex = index;

            if (character == ']' && --bracketDepth < 0)
            {
                errorMessage = $"Unexpected ']' at position {index + 1}.";
                return false;
            }

            currentToken.Append(character);
        }

        if (isInsideQuotes)
        {
            errorMessage = $"Unclosed quote at position {openQuoteIndex + 1}.";
            return false;
        }

        if (bracketDepth > 0)
        {
            errorMessage = $"Unclosed '[' at position {openBracketIndex + 1}.";
            return false;
        }

        if (hasToken) tokens.Enqueue(currentToken.ToString());
        return true;
    }
}
