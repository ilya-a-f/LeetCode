public class Solution
{
    public string MakeFancyString(IEnumerable<char> s, int count = 0, char prev = '\0') =>
        s.Aggregate(new StringBuilder(), (sb, c) => c switch
        {
            _ when c == prev && count >= 2 => sb,
            _ when c == prev && count < 2 => (sb.Append(c), count += 1).Item1,
            _ when c != prev => (sb.Append(c), count = 1, prev = c).Item1,
        }).ToString();
}