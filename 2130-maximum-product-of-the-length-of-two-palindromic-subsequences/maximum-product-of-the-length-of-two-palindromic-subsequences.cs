public class Solution
{
    public int MaxProduct(string s)
    {
        var seq1 = new List<char>();
        var seq2 = new List<char>();
        var result = 0;
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == s.Length)
            {
                if (IsPalindromic(seq1) && IsPalindromic(seq2))
                    result = Math.Max(result, seq1.Count * seq2.Count);

                return;
            }

            Generate(index + 1);

            seq1.Add(s[index]);
            Generate(index + 1);
            seq1.RemoveAt(seq1.Count - 1);

            seq2.Add(s[index]);
            Generate(index + 1);
            seq2.RemoveAt(seq2.Count - 1);
        }

        bool IsPalindromic(List<char> list)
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