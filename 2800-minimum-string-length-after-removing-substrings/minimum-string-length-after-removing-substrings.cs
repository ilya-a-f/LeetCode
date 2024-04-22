public class Solution
{
    public int MinLength(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (c == 'B' && stack.Any() && stack.Peek() == 'A' ||
                c == 'D' && stack.Any() && stack.Peek() == 'C')
                stack.Pop();
            else
                stack.Push(c);
        }

        return stack.Count;
    }
}