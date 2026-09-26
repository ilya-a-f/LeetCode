using System.Text.RegularExpressions;

public class Solution
{
    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        var regex = new Regex(@"\((?<key>\w+)\)");
        var values = new Dictionary<string, string>();

        foreach (var pair in knowledge)
            values.Add(pair[0], pair[1]);

        return regex.Replace(s, matched =>
        {
            var key = matched.Groups["key"].Value;
            return values.GetValueOrDefault(key, "?");
        });
    }
}