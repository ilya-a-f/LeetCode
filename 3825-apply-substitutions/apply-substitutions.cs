using System.Text.RegularExpressions;

public class Solution
{
    private static Regex Regex = new(@"%(?<key>[A-Z]+?)%");

    public string ApplySubstitutions(IList<IList<string>> replacements, string text)
    {
        var replDict = replacements.ToDictionary(r => r[0], r => r[1]);
        var subsDict = new Dictionary<string, string>();
        return Regex.Replace(text, MatchEvaluator);

        string MatchEvaluator(Match match)
        {
            var key = match.Groups["key"].Value;
            if (subsDict.TryGetValue(key, out var substitute))
                return substitute;

            var replacement = replDict[key];
            substitute = Regex.Replace(replacement, MatchEvaluator);
            return subsDict[key] = substitute;
        }
    }
}