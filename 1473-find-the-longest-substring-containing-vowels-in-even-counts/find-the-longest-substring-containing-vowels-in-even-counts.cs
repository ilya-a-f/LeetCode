public class Solution
{
    static readonly int mask = "aeiou".Aggregate(0,
        (a, v) => a | 1 << v);

    public int FindTheLongestSubstring(string s)
    {
        var dict = new Dictionary<int, int>();
        dict[0] = -1;
        var chars = 0;
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            chars ^= 1 << s[i];
            chars &= mask;

            dict.TryAdd(chars, i);

            if (dict.TryGetValue(chars, out var j))
                result = Math.Max(result, i - j);
        }

        return result;
    }
}