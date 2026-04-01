public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var count = input.Count('\n');
        Span<int> lengths = stackalloc int[count + 1];

        foreach (var line in input.EnumerateLines())
        {
            var index = line.IndexOfAnyExcept('\t');
            var name = line.Slice(index);
            var length = name.Length;

            if (index > 0)
                length += lengths[index - 1];

            if (name.Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                lengths[index] = length + 1; // directory
        }

        return longest;
    }
}