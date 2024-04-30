public class Solution
{
    public string RemoveOuterParentheses(string s, int d = 0) =>
        string.Concat(s.Where(c => c == '(' && d++ != 0 || c == ')' && --d != 0));
}