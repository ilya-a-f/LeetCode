public class Solution
{
    public string GenerateTag(string caption) =>
        string.Concat(caption
            .Split(' ', System.StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((w, i) => (i == 0 ? char.ToLower(w[0]) : char.ToUpper(w[0])) + w[1..].ToLower())
            .Prepend('#')
            .Take(100));
}