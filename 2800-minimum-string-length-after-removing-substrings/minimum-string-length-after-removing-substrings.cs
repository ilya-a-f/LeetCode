public class Solution
{
    public int MinLength(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (c == 'B' && stack.TryPeek(out var p1) && p1 == 'A' ||
                c == 'D' && stack.TryPeek(out var p2) && p2 == 'C')
                stack.Pop();
            else
                stack.Push(c);
        }

        return stack.Count;
    }
}