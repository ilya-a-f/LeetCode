using System.Text.RegularExpressions;

public class Solution
{
    private static Regex Regex = new(@"\((?<key>\w+)\)");

    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        var dict = new Dictionary<string, string>();

        foreach (var pair in knowledge)
            dict.Add(pair[0], pair[1]);

        return Regex.Replace(s, match => 
        {
            var key = match.Groups["key"].Value;
            return dict.GetValueOrDefault(key, "?");
        });
    }
}