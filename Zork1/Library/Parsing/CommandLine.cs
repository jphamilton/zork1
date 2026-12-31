
namespace Zork1.Library.Parsing;

/// <summary>
/// Takes input from command prompt and resolves it to
/// one or more normalized command strings. Stop words are
/// stripped.
/// </summary>
public static class CommandLine
{
    public static List<string> GetCommands(string input)
    {
        // start with some basic normalization
        input = input.Trim().ToLowerInvariant().Replace(".", " then ").Replace(",", " and ");

        // NOTE: input could be "take bottle and lamp" which is 1 command
        // or "open mailbox and read leaflet" which is 2 commands
        var tokens = input.Split(' ').Where(x => !string.IsNullOrEmpty(x)).ToList();

        if (tokens.Count == 0)
        {
            return [];
        }

        List<string> current = [];
        List<string> results = [];
        string lastToken = null;

        for (var i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i].ToLowerInvariant().Trim();

            // "n" and "get" are verbs too
            var isVerb = Dictionary.Verbs.Contains(ReplacedWords.Get(token));

            // "then" always starts a new command, but "and" may only be joining objects
            if (current.Count > 0 && (lastToken == "then" && token != "then" || lastToken == "and" && isVerb))
            {
                results.Add(string.Join(' ', current));
                current = [];
            }

            // "and then" and "then and" both mean "then"
            if (token != "and" || lastToken != "then")
            {
                lastToken = token;
            }

            if (!IgnoredWords.Contains(token))
            {
                current.Add(token);
            }
        }

        if (current.Count > 0 || results.Count == 0)
        {
            results.Add(string.Join(' ', current));
        }

        return results;
    }
}
