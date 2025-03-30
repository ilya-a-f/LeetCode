public class Solution
{
    public IList<int> PartitionLabels(string s)
    {
        var freq = new Dictionary<char, int>();
        foreach (var c in s)
            freq[c] = freq.GetValueOrDefault(c) + 1;

        return Partition().ToList();

        IEnumerable<int> Partition()
        {
            var length = 0;
            var letters = new HashSet<char>();

            foreach (var c in s)
            {
                length += 1;
                letters.Add(c);

                if (--freq[c] == 0)
                {
                    letters.Remove(c);
                }

                if (letters.Count == 0)
                {
                    yield return length;
                    length = 0;
                }
            }
        }
    }
}