public class Solution
{
    public IList<int> PartitionLabels(string s)
    {
        Span<int> freq = stackalloc int['z' + 1];
        foreach (var c in s)
            freq[c] += 1;

        var letters = 0;
        var current = 0;
        var result = new List<int>();

        foreach (var c in s)
        {
            current += 1;
            letters |= 1 << c;

            if (--freq[c] == 0)
                letters ^= 1 << c;
            
            if (letters == 0)
            {
                result.Add(current);
                current = 0;
            }
        }

        return result;
    }
}