public class Solution
{
    public int MaxProduct(string s)
    {
        var result = 0;
        var palindromes = GetPalindromes(s);
        Generate(index: 0, seq1: 0, seq2: 0);
        return result;

        void Generate(int index, int seq1, int seq2)
        {
            if (index == s.Length)
            {
                if (palindromes.Contains(seq1) && palindromes.Contains(seq2))
                {
                    var product = int.PopCount(seq1) * int.PopCount(seq2);
                    result = Math.Max(result, product);
                }

                return;
            }

            seq1 <<= 1;
            seq2 <<= 1;

            Generate(index + 1, seq1, seq2);
            Generate(index + 1, seq1 | 1, seq2);
            Generate(index + 1, seq1, seq2 | 1);
        }

        static HashSet<int> GetPalindromes(string s)
        {
            var palindromes = new HashSet<int>();
            var list = new List<char>();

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