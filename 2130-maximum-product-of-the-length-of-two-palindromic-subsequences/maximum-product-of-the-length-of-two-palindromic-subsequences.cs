public class Solution
{
    public int MaxProduct(string s)
    {
        var result = 0;
        var palindromes = GetPalindromes(s);

        foreach (var palindrom in palindromes)
        {
            var mask = ((1 << s.Length) - 1) ^ palindrom;
            var candidate = mask;

            while (candidate > 0)
            {
                if (palindromes.Contains(candidate))
                {
                    var len1 = int.PopCount(palindrom);
                    var len2 = int.PopCount(candidate);
                    result = Math.Max(result, len1 * len2);
                }

                // submask enumeration
                candidate -= 1;
                candidate &= mask;
            }
        }

        return result;

        static HashSet<int> GetPalindromes(string s)
        {
            var palindromes = new HashSet<int>();

            for (var mask = 0; mask < (1 << s.Length); mask++)
            {
                if (IsPalindromic(s, mask))
                    palindromes.Add(mask);
            }

            return palindromes;
        }

        static bool IsPalindromic(string s, int mask)
        {
            while (mask > 0)
            {
                var left = int.Log2(mask);
                var right = int.TrailingZeroCount(mask);
                mask ^= 1 << left | 1 << right;

                if (s[left] != s[right])
                    return false;
            }

            return true;
        }
    }
}