public class Solution
{
    public int LengthLongestPath(string input)
    {
        int index = 0, longest = 0;
        var count = input.Count('\n');
        var lengths = new int[count + 1];

        foreach (var line in input.EnumerateLines())
        {
            var i = line.IndexOfAnyExcept('\t');
            index = Math.Min(i, index);

            var length = line.Length - i;
            if (index > 0)
                length += lengths[index - 1];

            if (line.Slice(i).Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                lengths[index++] = length + 1; // directory
        }

        return longest;
    }
}