public class Solution
{
    public bool WordBreak(string s, IList<string> wordDict)
    {
        var memo = new HashSet<int>(s.Length);
        var words = wordDict.ToHashSet();
        return Solve(start: 0);

        bool Solve(int start)
        {
            if (start == s.Length)
                return true;

            if (memo.Contains(start))
                return false;

            for (var end = start + 1; end <= s.Length; end++)
                if (words.Contains(s[start..end]) && Solve(end))
                    return true;

            memo.Add(start);
            return false;
        }
    }
}