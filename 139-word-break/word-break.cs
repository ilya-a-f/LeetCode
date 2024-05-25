public class Solution
{
    public bool WordBreak(string s, IList<string> wordDict)
    {
        var words = wordDict.ToHashSet();
        var fails = new HashSet<int>();
        return Backtrack(start: 0);

        bool Backtrack(int start)
        {
            if (start == s.Length)
                return true;

            if (fails.Contains(start))
                return false;

            for (int i = start + 1; i <= s.Length; i++)
                if (words.Contains(s[start..i]) && Backtrack(i))
                    return true;

            fails.Add(start);
            return false;
        }
    }
}