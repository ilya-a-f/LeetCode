public class Solution
{
    public string MakeGood(string s) =>
        s.Aggregate(
            new StringBuilder(),
            (sb, c) => sb.Length == 0 ||
                char.IsUpper(sb[^1]) == char.IsUpper(c) ||
                char.ToUpper(sb[^1]) != char.ToUpper(c) ?
                sb.Append(c) : sb.Remove(sb.Length - 1, 1),
            sb => sb.ToString());
}