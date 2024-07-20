public class Solution
{
    public string ReverseParentheses(string s)
    {
        var chars = s.ToCharArray();
        var stack = new Stack<int>();
        
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
                stack.Push(i);

            if (s[i] == ')')
                chars.AsSpan((stack.Pop() + 1)..i).Reverse();
        }

        return string.Concat(chars.Where(char.IsLetter));
    }
}