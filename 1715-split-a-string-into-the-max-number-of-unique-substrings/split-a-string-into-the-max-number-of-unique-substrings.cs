public class Solution
{
    public int MaxUniqueSplit(string s)
    {
        var result = 0;
        var substrings = new HashSet<string>();
        Search(start: 0);
        return result;

        void Search(int start)
        {
            if (start == s.Length)
            {
                result = Math.Max(result, substrings.Count);
                return;
            }

            for (var i = start + 1; i <= s.Length; i++)
            {
                var substring = s[start..i];
                if (substrings.Add(substring))
                {
                    Search(i);
                    substrings.Remove(substring);
                }
            }
        }
    }
}