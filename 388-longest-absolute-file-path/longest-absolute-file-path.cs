public class Solution
{
    public int LengthLongestPath(string input)
    {
        var longest = 0;
        var span = input.AsSpan();
        var dirLengths = new Stack<int>();

        foreach (var range in span.Split('\n'))
        {
            var index = 0;
            var line = span[range];

            while (line[index] == '\t')
                index += 1;

            while (dirLengths.Count > index)
                dirLengths.Pop();

            dirLengths.TryPeek(out var length);
            length += line.Length - index;

            if (line[index..].Contains('.'))
                longest = Math.Max(longest, length); // file
            else
                dirLengths.Push(length + 1); // directory
        }

        return longest;
    }
}