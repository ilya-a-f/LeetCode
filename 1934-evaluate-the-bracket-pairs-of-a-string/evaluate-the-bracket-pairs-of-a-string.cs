using System.Text.RegularExpressions;

public class Solution
{
    private static Regex Regex = new(@"\((?<key>\w+)\)");

    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        var values = new Dictionary<string, string>();

        foreach (var pair in knowledge)
            values.Add(pair[0], pair[1]);

        return Regex.Replace(s, matched => 
        {
            var key = matched.Groups["key"].Value;
            return values.GetValueOrDefault(key, "?");
        });
    }
}