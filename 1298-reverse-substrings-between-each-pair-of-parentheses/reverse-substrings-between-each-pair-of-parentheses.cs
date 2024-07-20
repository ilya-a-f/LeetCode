public class Solution
{
    public string ReverseParentheses(string s)
    {
        var chars = s.ToCharArray();
        var stack = new Stack<int>();

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
                stack.Push(i + 1);

            if (s[i] == ')')
                chars.AsSpan(stack.Pop()..i).Reverse();
        }

        return string.Concat(chars.Where(char.IsLetter));
    }
}