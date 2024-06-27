public class Solution
{
    public int LongestValidParentheses(string s)
    {
        var stack = new Stack<int>();
        var valid = new bool[s.Length];

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
                stack.Push(i);
            else if (stack.Any())
                valid[stack.Pop()] = valid[i] = true;
        }

        var n = 0;
        return valid.DefaultIfEmpty().Max(v => n = v ? ++n : 0);
    }
}