public class Solution
{
    static Dictionary<string, int> categories = new()
    {
        ["electronics"] = 1,
        ["grocery"    ] = 2,
        ["pharmacy"   ] = 3,
        ["restaurant" ] = 4,
    };

    public IList<string> ValidateCoupons(string[] code, string[] businessLine, bool[] isActive) =>
        Enumerable.Range(0, code.Length)
            .Where(i =>
                isActive[i] &&
                code[i] != string.Empty &&
                categories.ContainsKey(businessLine[i]) &&
                code[i].All(c => char.IsLetterOrDigit(c) || c == '_'))
            .OrderBy(i => categories[businessLine[i]])
            .ThenBy(i => code[i], StringComparer.Ordinal)
            .Select(i => code[i])
            .ToList();
}