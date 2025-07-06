public class Solution
{
    static Dictionary<string, int> categories = new()
    {
        ["electronics"] = 1,
        ["grocery"]     = 2,
        ["pharmacy"]    = 3,
        ["restaurant"]  = 4,
    };

    public bool Rule1(string code) =>
        !string.IsNullOrEmpty(code) &&
        code.All(c => char.IsLetter(c) || char.IsDigit(c) || c == '_');
    
    public bool Rule2(string businessLine) =>
        categories.ContainsKey(businessLine);
    
    public bool Rule3(bool isActive) => isActive;

    public IList<string> ValidateCoupons(string[] code, string[] businessLine, bool[] isActive) =>
        Enumerable.Range(0, code.Length)
            .Where(i => Rule1(code[i]) && Rule2(businessLine[i]) && Rule3(isActive[i]))
            .OrderBy(i => (categories[businessLine[i]])).ThenBy(i => code[i], comparer)
            .Select(i => code[i]).ToList();
    
    static IComparer<string> comparer =
        Comparer<string>.Create((a, b) => string.CompareOrdinal(a, b));
}