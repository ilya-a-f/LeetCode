public class Solution
{
    public string MakeFancyString(string s, int count = 0, char prev = '\0') => s
        .Aggregate(new StringBuilder(), (sb, ch) => ch switch
        {
            _ when ch == prev && count >= 2 => sb,
            _ when ch == prev && count < 2 => (sb.Append(ch), count += 1).Item1,
            _ when ch != prev => (sb.Append(ch), count = 1, prev = ch).Item1,
        })
        .ToString();
}