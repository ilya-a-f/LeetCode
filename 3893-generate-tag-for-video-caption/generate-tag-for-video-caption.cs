public class Solution
{
    public string GenerateTag(string caption) =>
        string.Concat(caption
            .Split(' ', System.StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(w => w.Skip(1).Select(char.ToLower).Prepend(char.ToUpper(w[0])))
            .Select((c, i) => i == 0 ? char.ToLower(c) : c)
            .Prepend('#')
            .Take(100));
}