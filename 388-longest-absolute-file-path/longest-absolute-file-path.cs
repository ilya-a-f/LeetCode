public class Solution
{
    public int LengthLongestPath(string input)
    {
        var result = 0;
        var length = 0;
        var span = input.AsSpan();
        var stack = new Stack<int>();

        foreach (var range in span.Split('\n'))
        {
            var line = span[range];
            var depth = 0;
            var index = 0;

            for (; line[index] == '\t'; index++)
                depth += 1;

            while (stack.Count > depth)
                length -= stack.Pop();

            var isFile = line.Contains('.');
            var current = line.Length - index;

            if (isFile)
            {
                result = Math.Max(result, length + current);
            }
            else
            {
                length += current + 1;
                stack.Push(current + 1);
            }
        }

        return result;
    }
}