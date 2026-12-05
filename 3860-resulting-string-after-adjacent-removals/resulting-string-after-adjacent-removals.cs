public class Solution
{
    public string ResultingString(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            var prev = (c - 'a' + 25) % 26 + 'a';
            var next = (c - 'a' + 27) % 26 + 'a';

            if (stack.TryPeek(out var peek) &&
                (peek == prev || peek == next))
                stack.Pop();
            else
                stack.Push(c);
        }

        return string.Concat(stack.Reverse());
    }
}