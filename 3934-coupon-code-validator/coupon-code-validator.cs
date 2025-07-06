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
    [..
        from i in Enumerable.Range(0, code.Length)
        where !string.IsNullOrEmpty(code[i])
        where code[i].All(c => char.IsAsciiLetterOrDigit(c) || c == '_')
        where categories.ContainsKey(businessLine[i])
        where isActive[i]
        orderby categories[businessLine[i]], new OrdinalString(code[i])
        select code[i]
    ];

    record struct OrdinalString(string s) : IComparable<OrdinalString>
    {
        public int CompareTo(OrdinalString other) => string.CompareOrdinal(s, other.s);
    }
}