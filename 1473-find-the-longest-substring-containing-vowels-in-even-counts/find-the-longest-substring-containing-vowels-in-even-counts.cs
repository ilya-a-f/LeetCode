public class Solution
{
    const string vowels = "aeiou";

    public int FindTheLongestSubstring(string s)
    {
        var mask = 0;
        var chars = 0;
        var result = 0;
        var dict = new Dictionary<int, int>();
        dict[0] = -1;

        foreach (var c in vowels)
            mask |= 1 << c;

        for (var i = 0; i < s.Length; i++)
        {
            chars ^= 1 << s[i];
            chars &= mask;

            if (!dict.TryAdd(chars, i))
                result = Math.Max(result, i - dict[chars]);                
        }

        return result;
    }
}