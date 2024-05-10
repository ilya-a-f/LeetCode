public class Solution
{
    public string SortString(string s)
    {
        var chars = new SortedDictionary<char, int>();

        foreach (var c in s)
        {
            chars.TryAdd(c, 0);
            chars[c] += 1;
        }

        var result = new StringBuilder();

        while (chars.Count > 0)
        {
            AddIncreasing();
            AddDecreasing();
        }

        return result.ToString();

        void AddIncreasing()
        {
            foreach (var c in chars.Keys.ToList())
            {
                result.Append(c);
                if (--chars[c] == 0)
                    chars.Remove(c);
            }
        }

        void AddDecreasing()
        {
            foreach (var c in chars.Keys.Reverse())
            {
                result.Append(c);
                if (--chars[c] == 0)
                    chars.Remove(c);
            }
        }
    }
}