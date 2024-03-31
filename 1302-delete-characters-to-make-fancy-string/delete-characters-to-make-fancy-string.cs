public class Solution
{
    public string MakeFancyString(string s, int count = 0, char last = '\0') => s
        .Aggregate(new StringBuilder(), (sb, ch) => ch switch
        {
            _ when ch == last && count >= 2 => sb,
            _ when ch == last && count < 2 => (sb.Append(ch), count += 1).Item1,
            _ when ch != last => (sb.Append(ch), count = 1, last = ch).Item1,
        })
        .ToString();
}