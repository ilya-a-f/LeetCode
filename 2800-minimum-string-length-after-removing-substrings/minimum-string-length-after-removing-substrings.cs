public class Solution
{
    public int MinLength(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (stack.Any() && c == 'B' && stack.Peek() == 'A' ||
                stack.Any() && c == 'D' && stack.Peek() == 'C')
                stack.Pop();
            else
                stack.Push(c);
        }

        return stack.Count;
    }
}