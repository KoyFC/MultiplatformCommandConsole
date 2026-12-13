using System.Collections.Generic;

// Optional for parsers: the values autocomplete offers for their parameters
public interface IArgumentSuggester
{
    IEnumerable<string> GetSuggestions(KommandExecutor kommandExecutor);
}
