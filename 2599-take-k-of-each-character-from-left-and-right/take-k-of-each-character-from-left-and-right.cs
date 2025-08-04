public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var freq = new int[3];
        Array.Fill(freq, -k);

        foreach (var c in s)
            freq[c - 'a'] += 1;

        foreach (var f in freq)
            if (int.IsNegative(f))
                return -1;

        var begIdx = 0;
        var endIdx = 0;
        var maxLength = 0;

        for (; endIdx < s.Length; endIdx++)
        {
            var endChr = s[endIdx] - 'a';
            freq[endChr] -= 1;

            while (freq[endChr] < 0)
            {
                var begChr = s[begIdx] - 'a';
                freq[begChr] += 1;
                begIdx += 1;
            }

            var length = endIdx - begIdx + 1;
            maxLength = Math.Max(maxLength, length);
        }

        return s.Length - maxLength;
    }
}