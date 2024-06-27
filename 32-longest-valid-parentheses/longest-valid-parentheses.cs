public class Solution
{
    public int LongestValidParentheses(string s)
    {
        var stack = new Stack<int>();
        var valid = new bool[s.Length];

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
            {
                stack.Push(i);
            }
            else if (stack.Any())
            {
                var j = stack.Pop();
                valid[i] = true;
                valid[j] = true;
            }
        }

        var result = 0;
        var current = 0;
        foreach (var v in valid)
        {
            current = v ? current + 1 : 0;
            result = Math.Max(current, result);
        }
        return result;
    }
}