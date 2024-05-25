public class Solution
{
    public IList<string> WordBreak(string s, IList<string> wordDict)
    {
        var result = new List<string>();
        var words = wordDict.ToHashSet();
        backtrack(new List<string>(), 0);
        return result;

        void backtrack(List<string> current, int start)
        {
            if (start == s.Length)
            {
                result.Add(string.Join(" ", current));
                return;
            }

            for (int i = start; i <= s.Length; i++)
            {
                var word = s[start..i];
                if (words.Contains(word))
                {
                    current.Add(word);
                    backtrack(current, i);
                    current.RemoveAt(current.Count - 1);
                }
            }
        }
    }
}