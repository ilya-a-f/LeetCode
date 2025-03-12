public class Solution
{
    const int size = 'c' - 'a' + 1;

    public int NumberOfSubstrings(string s)
    {
        var result = 0;
        var last = new Dictionary<int, int>();
        var set = new SortedSet<int>();

        for (var i = 0; i < s.Length; i++)
        {
            if (last.TryGetValue(s[i], out var j))
                set.Remove(j);
            
            last[s[i]] = i;
            set.Add(i);

            if (last.Count == size)
                result += set.Min + 1;
        }

        return result;
    }
}