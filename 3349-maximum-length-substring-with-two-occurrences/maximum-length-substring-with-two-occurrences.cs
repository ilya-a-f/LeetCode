public class Solution
{
    public int MaximumLengthSubstring(string s)
    {
        var result = 0;
        var freq = new Dictionary<char, int>();

        for (var i = 0; i < s.Length; i++)
        {
            freq.Clear();

            for (var j = i; j < s.Length; j++)
            {
                var c = s[j];
                freq[c] = freq.GetValueOrDefault(c) + 1;
                if (freq[c] <= 2)
                    result = Math.Max(result, j-i+1);
                else
                    break;                    
            }
        }

        return result;
    }
}