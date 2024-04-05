public class Solution
{
    public string MakeGood(string s) =>
        s.Aggregate(string.Empty, (sb, c) => sb.Length == 0 ||
                char.IsUpper(sb[^1]) == char.IsUpper(c) ||
                char.ToUpper(sb[^1]) != char.ToUpper(c) ?
                sb + c : sb[..^1]);
}