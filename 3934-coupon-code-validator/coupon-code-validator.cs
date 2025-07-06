public class Solution
{
    static Dictionary<string, int> categories = new()
    {
        ["electronics"] = 1,
        ["grocery"    ] = 2,
        ["pharmacy"   ] = 3,
        ["restaurant" ] = 4,
    };

    public IList<string> ValidateCoupons(string[] codes, string[] businessLines, bool[] isActives) =>
    [..
        from i in Enumerable.Range(0, codes.Length)
        let code = codes[i]
        let businessLine = businessLines[i]
        let isActive = isActives[i]
        where !string.IsNullOrEmpty(code)
        where code.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')
        where categories.ContainsKey(businessLine)
        where isActive
        orderby categories[businessLine], new OrdinalString(code)
        select code
    ];

    record struct OrdinalString(string s) : IComparable<OrdinalString>
    {
        public int CompareTo(OrdinalString other) => string.CompareOrdinal(s, other.s);
    }
}