using System.Runtime.InteropServices;

public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var lengths = new List<int>();

        foreach (var line in input.EnumerateLines())
        {
            var index = line.LastIndexOf('\t') + 1;
            CollectionsMarshal.SetCount(lengths, index);

            var length = lengths.ElementAtOrDefault(^1);
            length += line.Length - index;

            if (line.Slice(index).Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                lengths.Add(length + 1); // directory
        }

        return longest;
    }
}