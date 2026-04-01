public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var span = input.AsSpan();
        var dirLengths = new Stack<int>();

        foreach (var range in span.Split('\n'))
        {
            var line = span[range];
            var depth = 0;
            var index = 0;

            for (; line[index] == '\t'; index++)
                depth += 1;

            while (dirLengths.Count > depth)
                dirLengths.Pop();

            dirLengths.TryPeek(out var length);
            length += line.Length - index;

            if (line.Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                dirLengths.Push(length + 1); // directory
        }

        return longest;
    }
}