public class Solution
{
    public int MaxFreqSum(string s)
    {
        var maxVowel = 0;
        var maxConsonant = 0;
        var freq = new Dictionary<int, int>();

        foreach (var c in s)
        {
            freq[c] = freq.GetValueOrDefault(c) + 1;

            if (IsVowel(c))
                maxVowel = Math.Max(maxVowel, freq[c]);
            else
                maxConsonant = Math.Max(maxConsonant, freq[c]);
        }

        return maxVowel + maxConsonant;

        bool IsVowel(char c) => c is 'a' or 'e' or 'i' or 'o' or 'u';
    }
}