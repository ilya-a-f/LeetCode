using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FindTheLongestSubstring(string s)
    {
        var mask = 0;
        var chars = 0;
        var result = 0;
        var dict = new Dictionary<int, int>()
        {
            [0] = -1,
        };

        foreach (var c in "aeiou")
            mask |= 1 << c;

        for (var i = 0; i < s.Length; i++)
        {
            chars ^= 1 << s[i];
            chars &= mask;

            ref var j = ref GetValueRefOrAddDefault(
                dict, chars, out var exists);

            if (exists)
                result = Math.Max(result, i - j);
            else
                j = i;
        }

        return result;
    }
}