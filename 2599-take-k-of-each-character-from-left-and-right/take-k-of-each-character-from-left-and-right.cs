public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var freq = new int['z' + 1];
        Array.Fill(freq, -k);

        foreach (var c in s)
            freq[c] += 1;

        if (freq['a'] < 0 || freq['b'] < 0 || freq['c'] < 0)
            return -1;

        var maxLength = 0;

        for (int i = 0, j = 0; i < s.Length; i++)
        {
            freq[s[i]] -= 1;

            while (freq[s[i]] < 0)
                freq[s[j++]] += 1;

            maxLength = Math.Max(maxLength, i - j + 1);
        }

        return s.Length - maxLength;
    }
}