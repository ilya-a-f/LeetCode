public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var result = int.MaxValue;
        Span<int> freq = stackalloc int['z' + 1];

        foreach (var c in s)
            freq[c] += 1;

        if (freq['a'] < k || freq['b'] < k || freq['c'] < k)
            return -1;

        for (int i = 0, j = 0; i < s.Length; i++)
        {
            freq[s[i]] -= 1;

            while (freq[s[i]] < k)
                freq[s[j++]] += 1;

            var minutes = s.Length + j - i - 1;
            result = Math.Min(result, minutes);
        }

        return result;
    }
}