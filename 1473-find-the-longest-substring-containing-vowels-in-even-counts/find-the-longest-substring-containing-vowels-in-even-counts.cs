public class Solution
{
    public int FindTheLongestSubstring(string s)
    {
        var mask = 0;
        var chars = 0;
        var result = 0;
        var dict = new Dictionary<int, int>(1 << "aeiou".Length + 1)
        {
            [0] = -1,
        };

        foreach (var c in "aeiou")
            mask |= 1 << c;

        for (var i = 0; i < s.Length; i++)
        {
            chars ^= 1 << s[i];
            chars &= mask;

            if (dict.TryGetValue(chars, out var j))
                result = Math.Max(result, i - j);
            else
                dict[chars] = i;
        }

        return result;
    }
}