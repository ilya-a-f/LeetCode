using System.Runtime.InteropServices;

public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var lengths = new List<int>();

        foreach (var line in input.EnumerateLines())
        {
            var index = line.IndexOfAnyExcept('\t');
            CollectionsMarshal.SetCount(lengths, index);

            var length = line.Length - index;
            if (lengths.Count > 0)
                length += lengths[^1];

            if (line.Slice(index).Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                lengths.Add(length + 1); // directory
        }

        return longest;
    }
}