using System.Runtime.InteropServices;

public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var dirLengths = new List<int>();

        foreach (var line in input.EnumerateLines())
        {
            var index = line.LastIndexOf('\t') + 1;
            CollectionsMarshal.SetCount(dirLengths, index);

            var length = dirLengths.Count > 0 ? dirLengths[^1] : 0;
            length += line.Length - index;

            if (line.Slice(index).Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                dirLengths.Add(length + 1); // directory
        }

        return longest;
    }
}