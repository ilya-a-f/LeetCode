using static System.StringSplitOptions;

public class Solution
{
    public string GenerateTag(string caption) =>
        string.Concat(caption
            .Split(' ', RemoveEmptyEntries)
            .SelectMany((w, i) => i == 0 ? w.ToLower() :
                char.ToUpper(w[0]) + w[1..].ToLower())
            .Prepend('#')
            .Take(100));
}