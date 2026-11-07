public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var n = s.Length;
        var prefix = new int[n];
        var suffix = new int[n];

        for (var i = 0; i < s.Length; i++)
        {
            var j = s.Length - i - 1;

            prefix[i] = 1 << s[i];
            suffix[j] = 1 << s[j];

            if (i - 1 >= 0)
                prefix[i] |= prefix[i - 1];
            
            if (j + 1 < n)
                suffix[j] |= suffix[j + 1];
        }

        var palindromes = new HashSet<string>();

        for (var i = 1; i < n - 1; i++)
        {
            var ends = prefix[i - 1] & suffix[i + 1];

            for (var j = 'a'; j <= 'z'; j++)
            {
                if (((ends >> j) & 1) != 0)
                    palindromes.Add($"{j}{s[i]}{j}");
            }
        }

        return palindromes.Count;        
    }
}