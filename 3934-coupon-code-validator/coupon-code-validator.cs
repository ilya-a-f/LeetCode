public class Solution
{
    static Dictionary<string, int> Categories = new()
    {
        ["electronics"] = 1,
        ["grocery"    ] = 2,
        ["pharmacy"   ] = 3,
        ["restaurant" ] = 4,
    };

    public IList<string> ValidateCoupons(string[] code, string[] businessLine, bool[] isActive) =>
    [..
        from i in Enumerable.Range(0, code.Length)
        where
            isActive[i] &&
            !string.IsNullOrEmpty(code[i]) &&
            Categories.ContainsKey(businessLine[i]) &&
            code[i].All(c => char.IsAsciiLetterOrDigit(c) || c == '_')            
        orderby Categories[businessLine[i]], new ByOrdinal(code[i])
        select code[i]
    ];

    record struct ByOrdinal(string s) : IComparable<ByOrdinal>
    {
        public int CompareTo(ByOrdinal other) => string.CompareOrdinal(s, other.s);
    }
}