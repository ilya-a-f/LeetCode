public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var dirLengths = new Stack<int>();

        foreach (var line in input.EnumerateLines())
        {
            var index = 0;

            while (line[index] == '\t')
                index += 1;

            while (dirLengths.Count > index)
                dirLengths.Pop();

            dirLengths.TryPeek(out var length);
            length += line.Length - index;

            if (line.Slice(index).Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                dirLengths.Push(length + 1); // directory
        }

        return longest;
    }
}