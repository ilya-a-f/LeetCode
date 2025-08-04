public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var freq = new int[3];
        Array.Fill(freq, -k);

        foreach (var c in s)
            freq[c - 'a'] += 1;

        if (freq.Any(int.IsNegative))
            return -1;

        var maxLength = 0;

        for (int i = 0, j = 0; i < s.Length; i++)
        {
            freq[s[i] - 'a'] -= 1;

            while (freq[s[i] - 'a'] < 0)
                freq[s[j++] - 'a'] += 1;

            maxLength = Math.Max(maxLength, i - j + 1);
        }

        return s.Length - maxLength;
    }
}