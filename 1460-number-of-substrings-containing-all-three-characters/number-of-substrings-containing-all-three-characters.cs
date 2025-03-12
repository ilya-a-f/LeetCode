public class Solution
{
    const int alphabet = 'c' - 'a' + 1;

    public int NumberOfSubstrings(string s)
    {
        var result = 0;
        var set = new SortedSet<int>();
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < s.Length; i++)
        {
            if (dict.TryGetValue(s[i], out var j))
                set.Remove(j);

            dict[s[i]] = i;
            set.Add(i);

            if (dict.Count == alphabet)
                result += set.Min + 1;
        }

        return result;
    }
}