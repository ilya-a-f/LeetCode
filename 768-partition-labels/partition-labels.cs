public class Solution
{
    public IList<int> PartitionLabels(string s)
    {
        var dict = s.GroupBy(c => c)
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        var length = 0;
        var result = new List<int>();
        var letters = new HashSet<char>();

        foreach (var c in s)
        {
            length += 1;
            letters.Add(c);

            if (--dict[c] == 0)
                letters.Remove(c);

            if (letters.Count == 0)
            {
                result.Add(length);
                length = 0;
            }
        }

        return result;
    }
}