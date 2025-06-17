public class Solution
{
    public string GenerateTag(string caption) => caption
        .Split(' ', System.StringSplitOptions.RemoveEmptyEntries)
        .SelectMany((w, i) => i == 0 ? ToCamelCase(w) : ToTitleCase(w))
        .Prepend('#')
        .Take(100)
        .Aggregate(new StringBuilder(), (sb, c) => sb.Append(c))
        .ToString();

    public string ToCamelCase(string w) =>
        char.ToLower(w[0]) + w[1..].ToLower();

    public string ToTitleCase(string w) =>
        char.ToUpper(w[0]) + w[1..].ToLower();
}