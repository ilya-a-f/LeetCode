public class Solution
{
    const int size = 'c' - 'a' + 1;

    public int NumberOfSubstrings(string s)
    {
        var result = 0;
        var last = new int[size];
        var set = new SortedSet<int>();
        Array.Fill(last, int.MinValue);

        for (var i = 0; i < s.Length; i++)
        {
            set.Remove(last[s[i] - 'a']);
            set.Add(last[s[i] - 'a'] = i);

            if (set.Count == size)
                result += set.Min + 1;
        }

        return result;
    }
}