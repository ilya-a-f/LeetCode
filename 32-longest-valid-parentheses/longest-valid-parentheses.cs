public class Solution
{
    public int LongestValidParentheses(string s)
    {
        var stack = new Stack<int>();
        var valid = new int[s.Length];

        for (var i = 0; i < s.Length; i++)
            if (s[i] == '(')
                stack.Push(i);
            else if (stack.Any())
                valid[i] = valid[stack.Pop()] = 1;

        var n = 0;
        return valid.DefaultIfEmpty(0).Max(v => n = (n + 1) * v);
    }
}