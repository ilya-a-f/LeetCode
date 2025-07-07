using System.Text.RegularExpressions;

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
                categories.ContainsKey(businessLine[i]) &&
                Regex.IsMatch(code[i], "^[_A-Za-z0-9]+$"))
            .OrderBy(i => categories[businessLine[i]])
            .ThenBy(i => code[i], StringComparer.Ordinal)
            .Select(i => code[i])
            .ToList();
}