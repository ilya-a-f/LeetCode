using Coupon = (string code, string businessLine, bool isActive);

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
        code.Zip(businessLine, isActive)
            .Cast<Coupon>()
            .Where(p =>
                p.isActive && p.code != string.Empty &&
                categories.ContainsKey(p.businessLine) &&
                p.code.All(c => char.IsLetterOrDigit(c) || c == '_'))
            .OrderBy(p => categories[p.businessLine])
            .ThenBy(p => p.code, StringComparer.Ordinal)
            .Select(p => p.code)
            .ToList();
}