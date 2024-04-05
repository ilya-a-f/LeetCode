public class Solution
{
    public string MakeGood(string s) =>
        s.Aggregate(
            new StringBuilder(),
            (sb, c) =>
                sb.Length > 0 &&
                char.ToUpper(sb[^1]) == char.ToUpper(c) &&
                char.IsUpper(sb[^1]) != char.IsUpper(c) ?
                sb.Remove(sb.Length - 1, 1) : sb.Append(c),
            sb => sb.ToString());
}