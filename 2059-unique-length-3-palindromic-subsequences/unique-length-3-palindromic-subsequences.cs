public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var fst = new Dictionary<char, int>();
        var lst = new Dictionary<char, int>();

        for (var i = 0; i < s.Length; i++)
        {
            fst.TryAdd(s[i], i);
            lst[s[i]] = i;
        }

        var result = 0;
        var unique = new HashSet<char>();

        foreach (var (chr, first) in fst)
        {
            var last = lst[chr];
            unique.Clear();

            for (var i = first + 1; i < last; i++)
            {
                if (unique.Add(s[i]))
                    result += 1;
            }
        }

        return result;
    }
}