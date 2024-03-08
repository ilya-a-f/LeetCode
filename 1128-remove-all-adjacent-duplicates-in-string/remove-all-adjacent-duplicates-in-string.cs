public class Solution
{
    public string RemoveDuplicates(string s) => s
        .Aggregate(new StringBuilder(),
            (sb, c) => sb.Length > 0 && sb[^1] == c ? sb.Remove(sb.Length - 1, 1) : sb.Append(c))
        .ToString();
}