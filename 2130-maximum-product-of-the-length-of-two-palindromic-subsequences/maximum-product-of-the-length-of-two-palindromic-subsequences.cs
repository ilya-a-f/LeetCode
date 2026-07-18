public class Solution
{
    public int MaxProduct(string s)
    {
        var result = 0;
        var palindromes = GetPalindromes(s);

        foreach (var palindrome1 in palindromes)
        foreach (var palindrome2 in palindromes)
        {
            if ((palindrome1 & palindrome2) == 0)
            {
                var l1 = int.PopCount(palindrome1);
                var l2 = int.PopCount(palindrome2);
                result = Math.Max(result, l1 * l2);
            }
        }

        return result;

        static List<int> GetPalindromes(string s)
        {
            var palindromes = new List<int>();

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

                if (s[^(left + 1)] != s[^(right + 1)])
                    return false;

                mask ^= 1 << left | 1 << right;
            }

            return true;
        }
    }
}