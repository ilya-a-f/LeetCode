public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var freq = new int[3];
        Array.Fill(freq, -k);

        foreach (var c in s)
            freq[c - 'a'] += 1;

        if (freq[0] < 0 ||
            freq[1] < 0 ||
            freq[2] < 0)
            return -1;

        var maxLength = 0;
        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            var endChr = s[end] - 'a';
            freq[endChr] -= 1;

            while (freq[endChr] < 0)
            {
                var begChr = s[beg] - 'a';
                freq[begChr] += 1;
                beg += 1;
            }

            var length = end - beg + 1;
            maxLength = Math.Max(maxLength, length);
        }

        return s.Length - maxLength;
    }
}