using System.Text.RegularExpressions;

public class Solution
{
    private static Regex Regex = new(@"%(?<key>\w+?)%");

    public string ApplySubstitutions(IList<IList<string>> replacements, string text)
    {
        var replDict = replacements.ToDictionary(r => r[0], r => r[1]);
        var subsDict = new Dictionary<string, string>();
        return Regex.Replace(text, MyMatchEvaluator);

        string MyMatchEvaluator(Match match)
        {
            var key = match.Groups["key"].Value;
            if (subsDict.TryGetValue(key, out var substitute))
                return substitute;
        
            var replacement = replDict[key];        
            substitute = Regex.Replace(replacement, MyMatchEvaluator);
            return subsDict[key] = substitute;
        }
    }
}