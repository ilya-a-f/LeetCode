using System.Text.RegularExpressions;

public class Solution
{
    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        var values = knowledge.ToDictionary(p => p[0], p => p[1]);

        return Regex.Replace(s, @"\((\w+)\)", match =>
            values.GetValueOrDefault(match.Groups[1].Value) ?? "?");
    }
}