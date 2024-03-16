public class Solution
{
    public string FreqAlphabets(string s) => s
        .Parse()
        .Aggregate(new StringBuilder(), (sb, num) =>
            sb.Append((char)(int.Parse(num) - 1 + 'a')))
        .ToString();
}

static class Extensions
{
    public static IEnumerable<string> Parse(this string s)
    {
        for (var i = 0; i < s.Length; i++)
        {
            if (i + 2 < s.Length && s[i + 2] == '#')
            {
                yield return s.Substring(i, 2);
                i += 2;
            }
            else
            {
                yield return s.Substring(i, 1);
            }
        }
    }
}