using System.Text.RegularExpressions;

public class Solution
{
    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        var values = knowledge.ToDictionary(p => p[0], p => p[1]);

        return Regex.Replace(s, @"\((?<key>\w+)\)", match =>
        {
            var key = match.Groups["key"].Value;
            return values.GetValueOrDefault(key, "?");
        });
    }
}