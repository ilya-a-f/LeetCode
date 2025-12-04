using System.Text.RegularExpressions;

public class Solution
{
    private static readonly Regex pattern = new(@"%(?<key>[A-Z])%");

    public string ApplySubstitutions(IList<IList<string>> replacements, string text)
    {
        var replacementDict = replacements.ToDictionary(r => r[0], r => r[1]);
        var substitutionDict = new Dictionary<string, string>();
        return pattern.Replace(text, MatchEvaluator);

        string MatchEvaluator(Match match)
        {
            var key = match.Groups["key"].Value;
            if (substitutionDict.TryGetValue(key, out var substitution))
                return substitution;

            var replacement = replacementDict[key];
            substitution = pattern.Replace(replacement, MatchEvaluator);
            return substitutionDict[key] = substitution;
        }
    }
}