public class Solution
{
    static Dictionary<string, int> categories = new()
    {
        ["electronics"] = 1,
        ["grocery"]     = 2,
        ["pharmacy"]    = 3,
        ["restaurant"]  = 4,
    };

    public IList<string> ValidateCoupons(string[] code, string[] businessLine, bool[] isActive) =>
        Enumerable.Range(0, code.Length)
            .Where(i => !string.IsNullOrEmpty(code[i]))
            .Where(i => code[i].All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
            .Where(i => categories.ContainsKey(businessLine[i]))
            .Where(i => isActive[i])
            .OrderBy(i => (categories[businessLine[i]]))
            .ThenBy(i => code[i], comparer)
            .Select(i => code[i])
            .ToList();
    
    static IComparer<string> comparer =
        Comparer<string>.Create((a, b) => string.CompareOrdinal(a, b));
}