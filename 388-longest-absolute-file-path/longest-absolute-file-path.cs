public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var count = input.Count('\n');
        var lengths = new int[count + 1];

        foreach (var line in input.EnumerateLines())
        {
            var index = line.IndexOfAnyExcept('\t');;

            var length = line.Length - index;
            if (index > 0)
                length += lengths[index - 1];

            if (line.Slice(index).Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                lengths[index] = length + 1; // directory
        }

        return longest;
    }
}