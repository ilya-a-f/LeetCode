public class Solution
{
    public string GenerateTag(string caption) =>
        string.Concat(caption
            .Split(' ', System.StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(w => char.ToUpper(w[0]) + w[1..].ToLower())
            .Select((c, i) => i == 0 ? char.ToLower(c) : c)
            .Prepend('#')
            .Take(100));
}