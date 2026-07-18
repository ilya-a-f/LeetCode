public class Solution
{
    public int MaxProduct(string s)
    {
        var result = 0;
        var palindromes = GetPalindromes(s);
        
        foreach (var palindrome1 in palindromes)
        foreach (var palindrome2 in palindromes)
        {
            if ((palindrome1 & palindrome2) != 0)
                continue;

            var len1 = int.PopCount(palindrome1);
            var len2 = int.PopCount(palindrome2);
            result = Math.Max(result, len1 * len2);
        }

        return result;

        static List<int> GetPalindromes(string s)
        {
            var list = new List<char>();
            var palindromes = new List<int>();

            for (var mask = 0; mask < (1 << s.Length); mask++)
            {
                list.Clear();

                for (var i = 0; i < s.Length; i++)
                {
                    if (((mask >> i) & 1) != 0)
                        list.Add(s[i]);
                }

                if (IsPalindromic(list))
                    palindromes.Add(mask);
            }

            return palindromes;
        }

        static bool IsPalindromic(List<char> list)
        {
            for (var i = 0; i < list.Count / 2; i++)
            {
                var j = list.Count - i - 1;
                if (list[i] != list[j])
                    return false;
            }

            return true;
        }
    }
}