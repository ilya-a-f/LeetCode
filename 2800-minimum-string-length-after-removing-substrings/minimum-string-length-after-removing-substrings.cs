public class Solution
{
    public int MinLength(string s)
    {
        var stack = new Stack<char>(['$']);

        foreach (var c in s)
        {
            if (c == 'B' && stack.Peek() == 'A' ||
                c == 'D' && stack.Peek() == 'C')
                stack.Pop();
            else
                stack.Push(c);
        }

        stack.Pop();
        return stack.Count;
    }
}