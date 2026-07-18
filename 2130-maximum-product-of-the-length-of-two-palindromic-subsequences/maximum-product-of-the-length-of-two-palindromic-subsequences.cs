public class Solution
{
    public int MaxProduct(string s)
    {
        var result = 0;
        var n = s.Length;
        var palindromes = GetPalindromes(s);

        foreach (var palindrome in palindromes)
        {
            var mask = ((1 << n) - 1) ^ palindrome;
            var candidate = mask;

            while (candidate > 0)
            {
                if (palindromes.Contains(candidate))
                {
                    var l1 = int.PopCount(palindrome);
                    var l2 = int.PopCount(candidate);
                    result = Math.Max(result, l1 * l2);
                }

                // subset enumeration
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

                if (s[left] != s[right])
                    return false;

                mask ^= 1 << left | 1 << right;
            }

            return true;
        }
    }
}