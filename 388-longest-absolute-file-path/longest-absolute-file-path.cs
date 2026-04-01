public class Solution
{
    public int LengthLongestPath(string input)
    {
        var result = 0;
        var line = string.Empty;
        var stack = new Stack<int>();
        var reader = new StringReader(input);
        var length = 0;

        while ((line = reader.ReadLine()) != null)
        {
            var depth = 0;
            var index = 0;

            for (; line[index] == '\t'; index++)
                depth += 1;

            while (stack.Count > depth)
                length -= stack.Pop();

            var isFile = line.IndexOf('.', index) != -1;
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