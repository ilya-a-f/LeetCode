public class Solution
{
    public int MaxFreqSum(string s)
    {
        var maxVowel = 0;
        var maxConsonant = 0;
        var freq = new Dictionary<int, int>();

        foreach (var c in s)
        {
            var f = freq[c] = freq.GetValueOrDefault(c) + 1;
            
            if (IsVowel(c))
                maxVowel = Math.Max(maxVowel, f);
            else
                maxConsonant = Math.Max(maxConsonant, f);
        }

        return maxVowel + maxConsonant;

        bool IsVowel(char c) => c is 'a' or 'e' or 'i' or 'o' or 'u';
    }
}