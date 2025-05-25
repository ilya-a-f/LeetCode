public class Solution
{
    public int LongestPalindrome(string[] words)
    {
        var freq = new Dictionary<string, int>();
        var pairs = 0;
        
        foreach (var word in words)
        {
            var reversed = "" + word[1] + word[0];
            if (freq.GetValueOrDefault(reversed) > 0)
            {
                pairs += 1;
                if (--freq[reversed] == 0)
                    freq.Remove(reversed);
            }
            else
            {
                freq[word] = freq.GetValueOrDefault(word) + 1;
            }            
        }

        var hasMiddle = freq.Keys.Any(w => w[0] == w[1]);
        return pairs * 4 + (hasMiddle ? 2 : 0);
    }
}