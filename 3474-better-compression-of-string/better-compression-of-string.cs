using System.Text.RegularExpressions;

public class Solution
{
    public string BetterCompression(string compressed)
    {
        var matches = Regex.Matches(compressed, "([a-z])([0-9]+)");
        var dict = new Dictionary<char, int>();

        foreach (Match match in matches)
        {
            var alpha = match.Groups[1].Value[0];
            var count = int.Parse(match.Groups[2].Value);

            if (!dict.TryAdd(alpha, count))
                dict[alpha] += count;
        }

        var result = new StringBuilder();

        for (var alpha = 'a'; alpha <= 'z'; alpha++)
        {
            if (dict.TryGetValue(alpha, out var count))
            {
                result.Append(alpha);
                result.Append(count);
            }
        }

        return result.ToString();
    }
}